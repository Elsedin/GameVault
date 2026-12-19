using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Acquisition requests (admin). Read endpoints for list and details.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class AcquisitionRequestsController(ISender sender) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<GetAcquisitionRequestByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var dto = await sender.Send(new GetAcquisitionRequestByIdQuery { Id = id }, ct);
        return dto;
    }

    [HttpGet]
    public async Task<PageResult<ListAcquisitionRequestsQueryDto>> List(
        [FromQuery] ListAcquisitionRequestsQuery query,
        CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }
}
