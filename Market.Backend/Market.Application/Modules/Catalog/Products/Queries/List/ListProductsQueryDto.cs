namespace Market.Application.Modules.Catalog.Products.Queries.List;

public sealed class ListProductsQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string? Description { get; set; }
    public required decimal PriceBam { get; set; }
    public required bool IsPublished { get; init; }
    public required ProductStatus Status { get; init; }

    /// <summary>Relative cover image URL or null.</summary>
    public required string? CoverImagePath { get; init; }
}
