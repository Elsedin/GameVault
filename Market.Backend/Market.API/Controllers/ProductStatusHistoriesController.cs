using Market.Application.Modules.Catalog.ProductStatusHistories.Queries.GetById;
using Market.Application.Modules.Catalog.ProductStatusHistories.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Product status history (admin). Read-only audit trail of who changed a product status, when and why.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class ProductStatusHistoriesController(ISender sender) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<GetProductStatusHistoryByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetProductStatusHistoryByIdQuery { Id = id }, ct);
    }

    [HttpGet]
    public async Task<PageResult<ListProductStatusHistoriesQueryDto>> List(
        [FromQuery] ListProductStatusHistoriesQuery query,
        CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
