namespace Market.Application.Modules.Catalog.DeveloperStudios.Queries.List;

public sealed class ListDeveloperStudiosQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListDeveloperStudiosQuery, List<ListDeveloperStudiosQueryDto>>
{
    public async Task<List<ListDeveloperStudiosQueryDto>> Handle(
        ListDeveloperStudiosQuery request,
        CancellationToken ct)
    {
        return await ctx.DeveloperStudios
            .AsNoTracking()
            .Where(s => s.IsEnabled)
            .OrderBy(s => s.Name)
            .Select(s => new ListDeveloperStudiosQueryDto
            {
                Id = s.Id,
                Name = s.Name
            })
            .ToListAsync(ct);
    }
}
