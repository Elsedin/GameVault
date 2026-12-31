using Market.Application.Modules.Sales.Payments;
using Market.Application.Modules.Sales.RefundRequests;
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

        if (stripeEvent.Type is StripePaymentRules.EventRefundCreated
            or StripePaymentRules.EventRefundUpdated
            or StripePaymentRules.EventRefundFailed)
        {
            await HandleRefundAsync(stripeEvent, ct);
            return;
        }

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

    private async Task HandleRefundAsync(StripeWebhookEvent stripeEvent, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(stripeEvent.RefundId)
            && string.IsNullOrWhiteSpace(stripeEvent.PaymentIntentId))
        {
            return;
        }

        var refund = await FindRefundAsync(stripeEvent, ct);
        if (refund is null)
            return;

        if (!StripePaymentRules.AmountMatches(
                refund.RefundAmount,
                refund.RefundCurrencyCode,
                stripeEvent.AmountMinorUnits,
                stripeEvent.CurrencyCode))
        {
            throw new MarketBusinessRuleException(
                "refund.amountMismatch",
                "Stripe refund amount or currency does not match the request.");
        }

        if (stripeEvent.Status != StripePaymentRules.RefundStatusSucceeded
            && stripeEvent.Type != StripePaymentRules.EventRefundFailed)
        {
            return;
        }

        if (stripeEvent.Status is StripePaymentRules.RefundStatusFailed or StripePaymentRules.RefundStatusCanceled
            || stripeEvent.Type == StripePaymentRules.EventRefundFailed)
        {
            return;
        }

        var order = await ctx.Orders.FirstOrDefaultAsync(o => o.Id == refund.OrderId, ct);
        if (order is null)
            return;

        if (string.IsNullOrWhiteSpace(refund.ProviderRefundId) && !string.IsNullOrWhiteSpace(stripeEvent.RefundId))
            refund.ProviderRefundId = stripeEvent.RefundId;

        RefundResultApplier.ApplyCompleted(refund, order, DateTime.UtcNow);
        await ctx.SaveChangesAsync(ct);
    }

    private async Task<RefundRequestEntity?> FindRefundAsync(StripeWebhookEvent stripeEvent, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(stripeEvent.RefundId))
        {
            var byRefundId = await ctx.RefundRequests
                .Where(r => r.ProviderRefundId == stripeEvent.RefundId)
                .OrderByDescending(r => r.Id)
                .FirstOrDefaultAsync(ct);

            if (byRefundId is not null)
                return byRefundId;
        }

        if (string.IsNullOrWhiteSpace(stripeEvent.PaymentIntentId))
            return null;

        var payment = await ctx.PaymentTransactions
            .Where(t => t.Provider == StripePaymentRules.Provider
                        && t.ProviderPaymentId == stripeEvent.PaymentIntentId)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct);

        if (payment is null)
            return null;

        return await ctx.RefundRequests
            .Where(r => r.PaymentTransactionId == payment.Id
                        && (r.Status == RefundRequestStatus.Approved
                            || r.Status == RefundRequestStatus.Completed))
            .OrderByDescending(r => r.Id)
            .FirstOrDefaultAsync(ct);
    }
}
