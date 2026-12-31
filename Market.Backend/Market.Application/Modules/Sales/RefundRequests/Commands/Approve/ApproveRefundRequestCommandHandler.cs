using Market.Application.Modules.Sales.Payments;
using Market.Application.Modules.Sales.RefundRequests.Queries;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Commands.Approve;

public sealed class ApproveRefundRequestCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IStripePaymentGateway stripe,
    IStripeSettings stripeSettings)
    : IRequestHandler<ApproveRefundRequestCommand, RefundRequestDto>
{
    public async Task<RefundRequestDto> Handle(ApproveRefundRequestCommand request, CancellationToken ct)
    {
        var adminId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("User is not signed in.");

        if (!stripeSettings.IsConfigured)
        {
            throw new MarketBusinessRuleException(
                "payment.stripe.notConfigured",
                "Stripe is not configured. Set Stripe:SecretKey and Stripe:PublishableKey.");
        }

        var refund = await ctx.RefundRequests.FirstOrDefaultAsync(r => r.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Refund request (ID={request.Id}) was not found.");

        if (!RefundRules.CanReview(refund.Status))
        {
            throw new MarketBusinessRuleException(
                "refund.notPending",
                "Only a pending refund request can be approved.");
        }

        var order = await ctx.Orders.FirstOrDefaultAsync(o => o.Id == refund.OrderId, ct)
            ?? throw new MarketNotFoundException($"Order (ID={refund.OrderId}) was not found.");

        if (order.Status != OrderStatusType.Paid)
        {
            throw new MarketBusinessRuleException(
                "refund.order.notPaid",
                "Only a paid order can be refunded.");
        }

        var payment = await ctx.PaymentTransactions.FirstOrDefaultAsync(t => t.Id == refund.PaymentTransactionId, ct)
            ?? throw new MarketNotFoundException($"Payment transaction (ID={refund.PaymentTransactionId}) was not found.");

        if (string.IsNullOrWhiteSpace(payment.ProviderPaymentId))
        {
            throw new MarketBusinessRuleException(
                "refund.payment.missingIntent",
                "The payment has no Stripe payment id.");
        }

        var stripeRefund = await stripe.RefundAsync(
            payment.ProviderPaymentId,
            StripePaymentRules.ToMinorUnits(refund.RefundAmount),
            $"refund-{refund.Id}",
            ct);

        if (!StripePaymentRules.AmountMatches(
                refund.RefundAmount,
                refund.RefundCurrencyCode,
                stripeRefund.AmountMinorUnits,
                stripeRefund.CurrencyCode))
        {
            throw new MarketBusinessRuleException(
                "refund.amountMismatch",
                "Stripe refund amount or currency does not match the request.");
        }

        var nowUtc = DateTime.UtcNow;
        refund.Status = RefundRequestStatus.Approved;
        refund.ReviewedByUserId = adminId;
        refund.ReviewedAtUtc = nowUtc;
        refund.ReviewComment = string.IsNullOrWhiteSpace(request.ReviewComment)
            ? null
            : request.ReviewComment.Trim();
        refund.ProviderRefundId = stripeRefund.Id;

        if (stripeRefund.Status == StripePaymentRules.RefundStatusSucceeded)
        {
            RefundResultApplier.ApplyCompleted(refund, order, nowUtc);
        }
        else if (stripeRefund.Status is StripePaymentRules.RefundStatusFailed or StripePaymentRules.RefundStatusCanceled)
        {
            throw new MarketBusinessRuleException(
                "refund.stripe.failed",
                stripeRefund.FailureMessage ?? "Stripe could not complete the refund.");
        }

        await ctx.SaveChangesAsync(ct);

        var userEmail = await ctx.Users
            .Where(u => u.Id == refund.UserId)
            .Select(u => u.Email)
            .FirstOrDefaultAsync(ct);

        return new RefundRequestDto
        {
            Id = refund.Id,
            OrderId = refund.OrderId,
            OrderNumber = order.OrderNumber,
            UserId = refund.UserId,
            UserEmail = userEmail,
            PaymentTransactionId = refund.PaymentTransactionId,
            Reason = refund.Reason,
            Status = refund.Status,
            RequestedAtUtc = refund.RequestedAtUtc,
            ReviewedAtUtc = refund.ReviewedAtUtc,
            ReviewComment = refund.ReviewComment,
            RefundCurrencyCode = refund.RefundCurrencyCode,
            RefundAmount = refund.RefundAmount,
            ExchangeRateUsed = refund.ExchangeRateUsed,
            ProviderRefundId = refund.ProviderRefundId,
            CompletedAtUtc = refund.CompletedAtUtc
        };
    }
}
