namespace Market.Application.Modules.Catalog.Genres.Queries.List;

public sealed class ListGenresQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListGenresQuery, List<ListGenresQueryDto>>
{
    public async Task<List<ListGenresQueryDto>> Handle(ListGenresQuery request, CancellationToken ct)
    {
        return await ctx.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new ListGenresQueryDto
            {
                Id = g.Id,
                Name = g.Name
            })
            .ToListAsync(ct);
    }
}
