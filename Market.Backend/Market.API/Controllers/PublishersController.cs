using Market.Application.Modules.Catalog.Publishers.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class PublishersController(ISender sender) : ControllerBase
{
    /// <summary>Enabled publishers (admin product form lookups).</summary>
    [HttpGet]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<List<ListPublishersQueryDto>> List(CancellationToken ct)
    {
        return await sender.Send(new ListPublishersQuery(), ct);
    }
}
