namespace Market.Application.Modules.Sales.RefundRequests.Queries.GetForOrder;

public sealed class GetRefundRequestForOrderQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<GetRefundRequestForOrderQuery, RefundRequestDto?>
{
    public async Task<RefundRequestDto?> Handle(GetRefundRequestForOrderQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("User is not signed in.");

        var order = await ctx.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, ct)
            ?? throw new MarketNotFoundException($"Order (ID={request.OrderId}) was not found.");

        if (!currentUser.IsAdmin && order.UserId != userId)
            throw new MarketNotFoundException($"Order (ID={request.OrderId}) was not found.");

        return await ctx.RefundRequests
            .AsNoTracking()
            .Where(r => r.OrderId == order.Id)
            .OrderByDescending(r => r.Id)
            .Select(r => new RefundRequestDto
            {
                Id = r.Id,
                OrderId = r.OrderId,
                OrderNumber = r.Order != null ? r.Order.OrderNumber : null,
                UserId = r.UserId,
                UserEmail = r.User != null ? r.User.Email : null,
                PaymentTransactionId = r.PaymentTransactionId,
                Reason = r.Reason,
                Status = r.Status,
                RequestedAtUtc = r.RequestedAtUtc,
                ReviewedAtUtc = r.ReviewedAtUtc,
                ReviewComment = r.ReviewComment,
                RefundCurrencyCode = r.RefundCurrencyCode,
                RefundAmount = r.RefundAmount,
                ExchangeRateUsed = r.ExchangeRateUsed,
                ProviderRefundId = r.ProviderRefundId,
                CompletedAtUtc = r.CompletedAtUtc
            })
            .FirstOrDefaultAsync(ct);
    }
}
