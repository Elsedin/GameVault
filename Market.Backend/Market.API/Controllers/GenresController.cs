using Market.Application.Modules.Catalog.Genres.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class GenresController(ISender sender) : ControllerBase
{
    /// <summary>All genres (admin product form lookups).</summary>
    [HttpGet]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<List<ListGenresQueryDto>> List(CancellationToken ct)
    {
        return await sender.Send(new ListGenresQuery(), ct);
    }
}
