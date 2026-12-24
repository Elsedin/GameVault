namespace Market.Application.Modules.Catalog.Products.Commands.Update;

public sealed class UpdateProductCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public int? PublisherId { get; set; }

    public int? DeveloperStudioId { get; set; }

    public decimal PriceBam { get; set; }

    /// <summary>
    /// When omitted, status is synced from <see cref="IsPublished"/> (legacy clients / tests).
    /// </summary>
    public ProductStatus? Status { get; set; }

    public int AvailableLicenseCount { get; set; }

    public required bool IsPublished { get; set; }

    /// <summary>Replaces the product's genre links.</summary>
    public List<int> GenreIds { get; set; } = [];

    /// <summary>Optional reason stored when the product status changes.</summary>
    public string? StatusChangeReason { get; set; }
}
