using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// A digital game sold in the catalog.
/// </summary>
public class ProductEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public int? PublisherId { get; set; }

    public PublisherEntity? Publisher { get; set; }

    public int? DeveloperStudioId { get; set; }

    public DeveloperStudioEntity? DeveloperStudio { get; set; }

    /// <summary>Sale price in the base currency (BAM).</summary>
    public decimal PriceBam { get; set; }

    /// <summary>
    /// Relative URL of the cover image, e.g. <c>/uploads/products/{guid}.webp</c>. (optional)
    /// </summary>
    public string? CoverImagePath { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Draft;

    public int AvailableLicenseCount { get; set; }

    public bool IsPublished { get; set; }

    public ICollection<ProductGenreEntity> ProductGenres { get; private set; } = new List<ProductGenreEntity>();

    public static class Constraints
    {
        public const int NameMaxLength = 150;

        public const int DescriptionMaxLength = 1000;

        public const int CoverImagePathMaxLength = 500;
    }
}
