namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;

public sealed class ListAcquisitionRequestsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListAcquisitionRequestsQuery, PageResult<ListAcquisitionRequestsQueryDto>>
{
    public async Task<PageResult<ListAcquisitionRequestsQueryDto>> Handle(
        ListAcquisitionRequestsQuery request,
        CancellationToken ct)
    {
        var q = ctx.AcquisitionRequests.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim().ToLower();
            q = q.Where(x =>
                x.RequestNumber.ToLower().Contains(searchTerm) ||
                x.ProposedProductName.ToLower().Contains(searchTerm));
        }

        if (request.Status is not null)
        {
            q = q.Where(x => x.Status == request.Status);
        }

        var projectedQuery = q
            .Select(x => new ListAcquisitionRequestsQueryDto
            {
                Id = x.Id,
                RequestNumber = x.RequestNumber,
                ProposedProductName = x.ProposedProductName,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier != null ? x.Supplier.Name : null,
                ProposedLicenseQty = x.ProposedLicenseQty,
                EstimatedCostBam = x.EstimatedCostBam,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc,
                SubmittedAtUtc = x.SubmittedAtUtc
            });

        projectedQuery = ApplySort(projectedQuery, request);

        return await PageResult<ListAcquisitionRequestsQueryDto>.FromQueryableAsync(
            projectedQuery, request.Paging, ct);
    }

    private static IQueryable<ListAcquisitionRequestsQueryDto> ApplySort(
        IQueryable<ListAcquisitionRequestsQueryDto> query,
        ListAcquisitionRequestsQuery request)
    {
        if (string.IsNullOrWhiteSpace(request.SortBy))
        {
            // Newest first; ThenByDescending(Id) keeps paging stable.
            return query
                .OrderByDescending(x => x.CreatedAtUtc)
                .ThenByDescending(x => x.Id);
        }

        var sortBy = request.SortBy.Trim();
        var desc = request.SortDesc;

        IOrderedQueryable<ListAcquisitionRequestsQueryDto> ordered = sortBy.ToLowerInvariant() switch
        {
            "requestnumber" => desc
                ? query.OrderByDescending(x => x.RequestNumber)
                : query.OrderBy(x => x.RequestNumber),
            "proposedproductname" => desc
                ? query.OrderByDescending(x => x.ProposedProductName)
                : query.OrderBy(x => x.ProposedProductName),
            "suppliername" => desc
                ? query.OrderByDescending(x => x.SupplierName)
                : query.OrderBy(x => x.SupplierName),
            "proposedlicenseqty" => desc
                ? query.OrderByDescending(x => x.ProposedLicenseQty)
                : query.OrderBy(x => x.ProposedLicenseQty),
            "estimatedcostbam" => desc
                ? query.OrderByDescending(x => x.EstimatedCostBam)
                : query.OrderBy(x => x.EstimatedCostBam),
            "status" => desc
                ? query.OrderByDescending(x => x.Status)
                : query.OrderBy(x => x.Status),
            "createdatutc" => desc
                ? query.OrderByDescending(x => x.CreatedAtUtc)
                : query.OrderBy(x => x.CreatedAtUtc),
            _ => query.OrderByDescending(x => x.CreatedAtUtc)
        };

        return desc
            ? ordered.ThenByDescending(x => x.Id)
            : ordered.ThenBy(x => x.Id);
    }
}
