using Market.Application.Modules.Sales.Payments;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Payments.Commands.Confirm;

public sealed class ConfirmOrderPaymentCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IStripePaymentGateway stripe)
    : IRequestHandler<ConfirmOrderPaymentCommand, ConfirmOrderPaymentCommandDto>
{
    public async Task<ConfirmOrderPaymentCommandDto> Handle(ConfirmOrderPaymentCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var transaction = await ctx.PaymentTransactions
            .FirstOrDefaultAsync(
                t => t.Id == request.TransactionId
                     && t.UserId == userId
                     && t.Provider == StripePaymentRules.Provider,
                ct)
            ?? throw new MarketNotFoundException($"Payment transaction (ID={request.TransactionId}) was not found.");

        var order = await ctx.Orders.FirstOrDefaultAsync(o => o.Id == transaction.OrderId, ct)
            ?? throw new MarketNotFoundException($"Narudžba (ID={transaction.OrderId}) nije pronađena.");

        if (transaction.Status == PaymentTransactionStatus.Succeeded && order.Status == OrderStatusType.Paid)
        {
            return ToDto(transaction, order, StripePaymentRules.StatusSucceeded);
        }

        if (string.IsNullOrWhiteSpace(transaction.ProviderPaymentId))
        {
            throw new MarketBusinessRuleException(
                "payment.missingIntent",
                "Payment transaction has no Stripe payment id.");
        }

        var intent = await stripe.GetAsync(transaction.ProviderPaymentId, ct);

        if (!StripePaymentRules.AmountMatches(transaction.Amount, transaction.CurrencyCode, intent.AmountMinorUnits, intent.CurrencyCode))
        {
            throw new MarketBusinessRuleException(
                "payment.amountMismatch",
                "Stripe payment amount or currency does not match the order.");
        }

        var nowUtc = DateTime.UtcNow;

        if (intent.Status == StripePaymentRules.StatusSucceeded)
        {
            transaction.Status = PaymentTransactionStatus.Succeeded;
            transaction.CompletedAtUtc = nowUtc;
            transaction.FailureReason = null;

            if (order.Status == OrderStatusType.Draft)
                order.Status = OrderStatusType.PendingPayment;

            if (order.Status == OrderStatusType.PendingPayment)
            {
                order.Status = OrderStatusType.Paid;
                order.PaidAtUtc = nowUtc;
            }
        }
        else if (intent.Status is StripePaymentRules.StatusRequiresPaymentMethod or StripePaymentRules.StatusCanceled
                 && !string.IsNullOrWhiteSpace(intent.FailureMessage))
        {
            transaction.Status = intent.Status == StripePaymentRules.StatusCanceled
                ? PaymentTransactionStatus.Cancelled
                : PaymentTransactionStatus.Failed;
            transaction.CompletedAtUtc = nowUtc;
            transaction.FailureReason = Truncate(intent.FailureMessage);
        }

        await ctx.SaveChangesAsync(ct);
        return ToDto(transaction, order, intent.Status);
    }

    private static ConfirmOrderPaymentCommandDto ToDto(
        PaymentTransactionEntity transaction,
        OrderEntity order,
        string stripeStatus)
    {
        return new ConfirmOrderPaymentCommandDto
        {
            TransactionId = transaction.Id,
            OrderId = order.Id,
            TransactionStatus = transaction.Status,
            OrderStatus = order.Status,
            StripeStatus = stripeStatus
        };
    }

    private static string Truncate(string value)
    {
        const int max = PaymentTransactionEntity.Constraints.FailureReasonMaxLength;
        return value.Length <= max ? value : value[..max];
    }
}
