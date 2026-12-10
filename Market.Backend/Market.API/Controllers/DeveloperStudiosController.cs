using Market.Application.Modules.Catalog.DeveloperStudios.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class DeveloperStudiosController(ISender sender) : ControllerBase
{
    /// <summary>Enabled developer studios (admin product form lookups).</summary>
    [HttpGet]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<List<ListDeveloperStudiosQueryDto>> List(CancellationToken ct)
    {
        return await sender.Send(new ListDeveloperStudiosQuery(), ct);
    }
}
