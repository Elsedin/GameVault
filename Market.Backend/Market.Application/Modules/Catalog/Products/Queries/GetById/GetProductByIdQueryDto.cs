namespace Market.Application.Modules.Catalog.Products.Queries.GetById;

public class GetProductByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string? Description { get; set; }
    public required decimal PriceBam { get; set; }
    public required bool IsPublished { get; init; }
    public required ProductStatus Status { get; init; }
    public required string? CoverImagePath { get; init; }
}
