namespace Market.Application.Modules.Catalog.ProductStatusHistories.Queries.List;

public sealed class ListProductStatusHistoriesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListProductStatusHistoriesQuery, PageResult<ListProductStatusHistoriesQueryDto>>
{
    public async Task<PageResult<ListProductStatusHistoriesQueryDto>> Handle(
        ListProductStatusHistoriesQuery request,
        CancellationToken ct)
    {
        var q = ctx.ProductStatusHistories.AsNoTracking();

        if (request.ProductId is int productId)
        {
            q = q.Where(x => x.ProductId == productId);
        }

        if (request.ChangedByUserId is int userId)
        {
            q = q.Where(x => x.ChangedByUserId == userId);
        }

        if (request.FromStatus is ProductStatus fromStatus)
        {
            q = q.Where(x => x.FromStatus == fromStatus);
        }

        if (request.ToStatus is ProductStatus toStatus)
        {
            q = q.Where(x => x.ToStatus == toStatus);
        }

        if (request.DateFrom is DateOnly dateFrom)
        {
            var fromUtc = dateFrom.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(x => x.ChangedAtUtc >= fromUtc);
        }

        if (request.DateTo is DateOnly dateTo)
        {
            var toExclusiveUtc = dateTo.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(x => x.ChangedAtUtc < toExclusiveUtc);
        }

        var projectedQuery = q
            .OrderByDescending(x => x.ChangedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListProductStatusHistoriesQueryDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product != null ? x.Product.Name : null,
                FromStatus = x.FromStatus,
                ToStatus = x.ToStatus,
                Reason = x.Reason,
                ChangedByUserId = x.ChangedByUserId,
                ChangedByUserName = x.ChangedByUser != null
                    ? x.ChangedByUser.Firstname + " " + x.ChangedByUser.Lastname
                    : string.Empty,
                ChangedAtUtc = x.ChangedAtUtc
            });

        return await PageResult<ListProductStatusHistoriesQueryDto>.FromQueryableAsync(
            projectedQuery, request.Paging, ct);
    }
}
