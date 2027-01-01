using Market.Application.Modules.Dashboard.Queries.GetCatalogStats;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Admin dashboard stats for catalog and acquisition charts.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class DashboardController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Counts of acquisition requests and products grouped by status.
    /// Example: <c>GET /Dashboard/catalog-stats</c>.
    /// </summary>
    [HttpGet("catalog-stats")]
    public async Task<GetCatalogDashboardStatsQueryDto> CatalogStats(CancellationToken ct)
    {
        return await sender.Send(new GetCatalogDashboardStatsQuery(), ct);
    }
}
