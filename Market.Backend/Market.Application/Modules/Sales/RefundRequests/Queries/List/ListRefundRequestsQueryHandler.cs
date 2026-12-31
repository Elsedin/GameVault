namespace Market.Application.Modules.Sales.RefundRequests.Queries.List;

public sealed class ListRefundRequestsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListRefundRequestsQuery, PageResult<RefundRequestDto>>
{
    public async Task<PageResult<RefundRequestDto>> Handle(ListRefundRequestsQuery request, CancellationToken ct)
    {
        var q = ctx.RefundRequests.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim().ToLower();
            q = q.Where(x =>
                (x.Order != null && x.Order.OrderNumber.ToLower().Contains(searchTerm)) ||
                (x.User != null && x.User.Email.ToLower().Contains(searchTerm)));
        }

        if (request.Status is not null)
            q = q.Where(x => x.Status == request.Status);

        var projected = q.Select(r => new RefundRequestDto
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
        });

        projected = ApplySort(projected, request);

        return await PageResult<RefundRequestDto>.FromQueryableAsync(projected, request.Paging, ct);
    }

    private static IQueryable<RefundRequestDto> ApplySort(
        IQueryable<RefundRequestDto> query,
        ListRefundRequestsQuery request)
    {
        if (string.IsNullOrWhiteSpace(request.SortBy))
        {
            return query
                .OrderByDescending(x => x.RequestedAtUtc)
                .ThenByDescending(x => x.Id);
        }

        var desc = request.SortDesc;
        IOrderedQueryable<RefundRequestDto> ordered = request.SortBy.Trim().ToLowerInvariant() switch
        {
            "ordernumber" => desc ? query.OrderByDescending(x => x.OrderNumber) : query.OrderBy(x => x.OrderNumber),
            "useremail" => desc ? query.OrderByDescending(x => x.UserEmail) : query.OrderBy(x => x.UserEmail),
            "status" => desc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
            "refundamount" => desc ? query.OrderByDescending(x => x.RefundAmount) : query.OrderBy(x => x.RefundAmount),
            "requestedatutc" => desc ? query.OrderByDescending(x => x.RequestedAtUtc) : query.OrderBy(x => x.RequestedAtUtc),
            _ => query.OrderByDescending(x => x.RequestedAtUtc)
        };

        return desc ? ordered.ThenByDescending(x => x.Id) : ordered.ThenBy(x => x.Id);
    }
}
