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

        // Newest first; ThenByDescending(Id) keeps paging stable.
        var projectedQuery = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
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

        return await PageResult<ListAcquisitionRequestsQueryDto>.FromQueryableAsync(
            projectedQuery, request.Paging, ct);
    }
}
