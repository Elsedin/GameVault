using Market.Application.Modules.Sales.Payments;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Payments.Commands.Start;

public sealed class StartOrderPaymentCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IStripePaymentGateway stripe,
    IStripeSettings stripeSettings)
    : IRequestHandler<StartOrderPaymentCommand, StartOrderPaymentCommandDto>
{
    public async Task<StartOrderPaymentCommandDto> Handle(StartOrderPaymentCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        if (!stripeSettings.IsConfigured)
        {
            throw new MarketBusinessRuleException(
                "payment.stripe.notConfigured",
                "Stripe is not configured. Set Stripe:SecretKey and Stripe:PublishableKey.");
        }

        var order = await ctx.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId && o.UserId == userId, ct)
            ?? throw new MarketNotFoundException($"Narudžba (ID={request.OrderId}) nije pronađena.");

        if (!StripePaymentRules.CanStartPayment(order.Status))
        {
            throw new MarketBusinessRuleException(
                "payment.order.notPayable",
                $"Narudžba {order.OrderNumber} se ne može platiti u statusu {order.Status}.");
        }

        var pending = await ctx.PaymentTransactions
            .Where(t => t.OrderId == order.Id
                        && t.Provider == StripePaymentRules.Provider
                        && t.Status == PaymentTransactionStatus.Pending
                        && t.ProviderPaymentId != null)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct);

        if (pending is not null)
        {
            var existing = await stripe.GetAsync(pending.ProviderPaymentId!, ct);

            if (existing.Status == StripePaymentRules.StatusSucceeded)
            {
                throw new MarketBusinessRuleException(
                    "payment.alreadySucceeded",
                    "Ovo plaćanje je već uspjelo. Potvrdite ga prije novog pokušaja.");
            }

            if (existing.Status != StripePaymentRules.StatusCanceled
                && StripePaymentRules.AmountMatches(order.TotalAmount, order.CurrencyCode, existing.AmountMinorUnits, existing.CurrencyCode))
            {
                return ToDto(pending, existing.ClientSecret, order);
            }

            pending.Status = PaymentTransactionStatus.Cancelled;
            pending.CompletedAtUtc = DateTime.UtcNow;
            pending.FailureReason = "Payment intent no longer matches the order.";
        }

        var previousAttempts = await ctx.PaymentTransactions.CountAsync(
            t => t.OrderId == order.Id && t.Provider == StripePaymentRules.Provider,
            ct);

        var intent = await stripe.CreateAsync(
            StripePaymentRules.ToMinorUnits(order.TotalAmount),
            order.CurrencyCode,
            order.Id,
            order.OrderNumber,
            $"order-{order.Id}-{order.CurrencyCode}-{StripePaymentRules.ToMinorUnits(order.TotalAmount)}-a{previousAttempts + 1}",
            ct);

        if (order.Status == OrderStatusType.Draft)
            order.Status = OrderStatusType.PendingPayment;

        var transaction = new PaymentTransactionEntity
        {
            OrderId = order.Id,
            UserId = order.UserId,
            Provider = StripePaymentRules.Provider,
            ProviderPaymentId = intent.Id,
            Status = PaymentTransactionStatus.Pending,
            CurrencyCode = order.CurrencyCode,
            Amount = order.TotalAmount,
            ExchangeRateUsed = order.ExchangeRateUsed,
            AmountBam = order.TotalAmountBam
        };

        ctx.PaymentTransactions.Add(transaction);
        await ctx.SaveChangesAsync(ct);

        return ToDto(transaction, intent.ClientSecret, order);
    }

    private StartOrderPaymentCommandDto ToDto(
        PaymentTransactionEntity transaction,
        string clientSecret,
        OrderEntity order)
    {
        return new StartOrderPaymentCommandDto
        {
            TransactionId = transaction.Id,
            OrderId = order.Id,
            ClientSecret = clientSecret,
            PublishableKey = stripeSettings.PublishableKey,
            Amount = order.TotalAmount,
            CurrencyCode = order.CurrencyCode
        };
    }
}
