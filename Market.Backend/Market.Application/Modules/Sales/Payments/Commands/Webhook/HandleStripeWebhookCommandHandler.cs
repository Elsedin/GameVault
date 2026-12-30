using Market.Application.Modules.Sales.Payments;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Payments.Commands.Webhook;

public sealed class HandleStripeWebhookCommandHandler(
    IAppDbContext ctx,
    IStripeWebhookParser parser)
    : IRequestHandler<HandleStripeWebhookCommand>
{
    public async Task Handle(HandleStripeWebhookCommand request, CancellationToken ct)
    {
        var stripeEvent = parser.Parse(request.Payload, request.SignatureHeader);

        if (stripeEvent.Type is not StripePaymentRules.EventPaymentIntentSucceeded
            and not StripePaymentRules.EventPaymentIntentFailed)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(stripeEvent.PaymentIntentId))
            return;

        var transaction = await ctx.PaymentTransactions
            .Where(t => t.Provider == StripePaymentRules.Provider
                        && t.ProviderPaymentId == stripeEvent.PaymentIntentId)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct);

        if (transaction is null)
            return;

        var order = await ctx.Orders.FirstOrDefaultAsync(o => o.Id == transaction.OrderId, ct);
        if (order is null)
            return;

        if (!StripePaymentRules.AmountMatches(
                transaction.Amount,
                transaction.CurrencyCode,
                stripeEvent.AmountMinorUnits,
                stripeEvent.CurrencyCode))
        {
            throw new MarketBusinessRuleException(
                "payment.amountMismatch",
                "Stripe payment amount or currency does not match the order.");
        }

        var nowUtc = DateTime.UtcNow;

        if (stripeEvent.Type == StripePaymentRules.EventPaymentIntentSucceeded)
        {
            StripePaymentResultApplier.ApplySucceeded(transaction, order, nowUtc);
        }
        else
        {
            var reason = string.IsNullOrWhiteSpace(stripeEvent.FailureMessage)
                ? "Card payment failed."
                : stripeEvent.FailureMessage;
            StripePaymentResultApplier.ApplyFailed(transaction, reason, nowUtc);
        }

        await ctx.SaveChangesAsync(ct);
    }
}
