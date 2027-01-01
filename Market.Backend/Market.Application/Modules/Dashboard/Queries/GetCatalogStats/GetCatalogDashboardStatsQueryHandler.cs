using Market.Domain.Entities.Acquisition;

namespace Market.Application.Modules.Dashboard.Queries.GetCatalogStats;

public sealed class GetCatalogDashboardStatsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetCatalogDashboardStatsQuery, GetCatalogDashboardStatsQueryDto>
{
    public async Task<GetCatalogDashboardStatsQueryDto> Handle(
        GetCatalogDashboardStatsQuery request,
        CancellationToken ct)
    {
        var acquisitionCounts = await ctx.AcquisitionRequests
            .AsNoTracking()
            .GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var productCounts = await ctx.Products
            .AsNoTracking()
            .GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return new GetCatalogDashboardStatsQueryDto
        {
            AcquisitionRequestsByStatus = Enum.GetValues<AcquisitionRequestStatus>()
                .Select(status => new AcquisitionRequestStatusCountDto
                {
                    Status = status,
                    Count = acquisitionCounts.FirstOrDefault(x => x.Status == status)?.Count ?? 0
                })
                .ToList(),
            ProductsByStatus = Enum.GetValues<ProductStatus>()
                .Select(status => new ProductStatusCountDto
                {
                    Status = status,
                    Count = productCounts.FirstOrDefault(x => x.Status == status)?.Count ?? 0
                })
                .ToList()
        };
    }
}
