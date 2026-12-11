namespace Market.Application.Modules.Catalog.CatalogHome.Queries.GetCatalogHome;

/// <summary>
/// Reads the home page data directly from the database on every request.
/// </summary>
public sealed class GetCatalogHomeQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetCatalogHomeQuery, GetCatalogHomeQueryDto>
{
    public async Task<GetCatalogHomeQueryDto> Handle(GetCatalogHomeQuery request, CancellationToken ct)
    {
        var categoryLimit = Math.Clamp(request.CategoryLimit, 1, GetCatalogHomeQuery.MaxCategoryLimit);
        var productLimit = Math.Clamp(request.ProductLimit, 1, GetCatalogHomeQuery.MaxProductLimit);

        var genres = ctx.Genres.AsNoTracking();
        var visibleProducts = ctx.Products.AsNoTracking().Where(p => p.IsPublished);

        var categories = await genres
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Take(categoryLimit)
            .Select(c => new GetCatalogHomeQueryDtoCategory
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync(ct);

        var newestProducts = await visibleProducts
            .OrderByDescending(p => p.CreatedAtUtc)
            .ThenByDescending(p => p.Id)
            .Take(productLimit)
            .Select(p => new GetCatalogHomeQueryDtoProduct
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                PriceBam = p.PriceBam,
                CoverImagePath = p.CoverImagePath
            })
            .ToListAsync(ct);

        return new GetCatalogHomeQueryDto
        {
            Categories = categories,
            NewestProducts = newestProducts,
            Stats = new GetCatalogHomeQueryDtoStats
            {
                TotalCategories = await genres.CountAsync(ct),
                TotalProducts = await visibleProducts.CountAsync(ct)
            }
        };
    }
}
