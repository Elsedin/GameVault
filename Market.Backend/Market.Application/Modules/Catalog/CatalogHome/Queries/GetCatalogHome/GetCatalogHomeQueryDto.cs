namespace Market.Application.Modules.Catalog.CatalogHome.Queries.GetCatalogHome;

public sealed class GetCatalogHomeQueryDto
{
    public required List<GetCatalogHomeQueryDtoCategory> Categories { get; init; }
    public required List<GetCatalogHomeQueryDtoProduct> NewestProducts { get; init; }
    public required GetCatalogHomeQueryDtoStats Stats { get; init; }
}

public sealed class GetCatalogHomeQueryDtoCategory
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}

public sealed class GetCatalogHomeQueryDtoProduct
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string? Description { get; init; }
    public required decimal PriceBam { get; init; }
    public required string? CoverImagePath { get; init; }
}

public sealed class GetCatalogHomeQueryDtoStats
{
    public required int TotalCategories { get; init; }

    public required int TotalProducts { get; init; }
}
