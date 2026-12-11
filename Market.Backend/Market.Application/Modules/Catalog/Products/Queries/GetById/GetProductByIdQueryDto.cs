namespace Market.Application.Modules.Catalog.Products.Queries.GetById;

public class GetProductByIdQueryDto
{
    public required int Id { get; init; }

    public required string Name { get; init; }

    public required string? Description { get; set; }

    public required DateTime? ReleaseDate { get; init; }

    public required int? PublisherId { get; init; }

    public required string? PublisherName { get; init; }

    public required int? DeveloperStudioId { get; init; }

    public required string? DeveloperStudioName { get; init; }

    public required decimal PriceBam { get; set; }

    public required ProductStatus Status { get; init; }

    public required int AvailableLicenseCount { get; init; }

    public required bool IsPublished { get; init; }

    /// <summary>Relative cover image URL or null.</summary>
    public required string? CoverImagePath { get; init; }

    public required IReadOnlyList<int> GenreIds { get; init; }
}
