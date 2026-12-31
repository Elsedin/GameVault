using Market.Application.Modules.Sales.Payments;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Commands.Create;

public sealed class CreateRefundRequestCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<CreateRefundRequestCommand, int>
{
    public async Task<int> Handle(CreateRefundRequestCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("User is not signed in.");

        var order = await ctx.Orders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId && o.UserId == userId, ct)
            ?? throw new MarketNotFoundException($"Order (ID={request.OrderId}) was not found.");

        if (order.Status != OrderStatusType.Paid)
        {
            throw new MarketBusinessRuleException(
                "refund.order.notPaid",
                "Only a paid order can be refunded.");
        }

        if (order.PaidAtUtc is not DateTime paidAtUtc
            || !RefundRules.IsWithinRequestWindow(paidAtUtc, DateTime.UtcNow))
        {
            throw new MarketBusinessRuleException(
                "refund.window.expired",
                "A refund can be requested only within 14 days of payment.");
        }

        var blocking = await ctx.RefundRequests.AnyAsync(
            r => r.OrderId == order.Id
                 && (r.Status == RefundRequestStatus.Pending
                     || r.Status == RefundRequestStatus.Approved
                     || r.Status == RefundRequestStatus.Completed),
            ct);

        if (blocking)
        {
            throw new MarketBusinessRuleException(
                "refund.alreadyExists",
                "This order already has an active or completed refund request.");
        }

        var payment = await ctx.PaymentTransactions
            .Where(t => t.OrderId == order.Id
                        && t.Provider == StripePaymentRules.Provider
                        && t.Status == PaymentTransactionStatus.Succeeded)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketBusinessRuleException(
                "refund.payment.missing",
                "The paid order has no successful Stripe payment.");

        var entity = new RefundRequestEntity
        {
            OrderId = order.Id,
            UserId = userId,
            PaymentTransactionId = payment.Id,
            Reason = request.Reason.Trim(),
            Status = RefundRequestStatus.Pending,
            RequestedAtUtc = DateTime.UtcNow,
            RefundCurrencyCode = payment.CurrencyCode,
            RefundAmount = payment.Amount,
            ExchangeRateUsed = payment.ExchangeRateUsed
        };

        ctx.RefundRequests.Add(entity);
        await ctx.SaveChangesAsync(ct);
        return entity.Id;
    }
}
