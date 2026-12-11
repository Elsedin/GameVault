namespace Market.Application.Modules.Catalog.Publishers.Queries.List;

public sealed class ListPublishersQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListPublishersQuery, List<ListPublishersQueryDto>>
{
    public async Task<List<ListPublishersQueryDto>> Handle(ListPublishersQuery request, CancellationToken ct)
    {
        return await ctx.Publishers
            .AsNoTracking()
            .Where(p => p.IsEnabled)
            .OrderBy(p => p.Name)
            .Select(p => new ListPublishersQueryDto
            {
                Id = p.Id,
                Name = p.Name
            })
            .ToListAsync(ct);
    }
}
