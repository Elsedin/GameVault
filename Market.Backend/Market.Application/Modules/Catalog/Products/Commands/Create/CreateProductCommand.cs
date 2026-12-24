namespace Market.Application.Modules.Catalog.Products.Commands.Create;

public class CreateProductCommand : IRequest<int>
{
    public required string Name { get; set; }

    public string? Description { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public int? PublisherId { get; set; }

    public int? DeveloperStudioId { get; set; }

    public decimal PriceBam { get; set; }

    /// <summary>
    /// Lifecycle status. When omitted, Draft/Published is derived from <see cref="IsPublished"/>.
    /// </summary>
    public ProductStatus? Status { get; set; }

    public int AvailableLicenseCount { get; set; }

    /// <summary>
    /// New products are published unless the client sends <c>false</c>.
    /// </summary>
    public bool IsPublished { get; set; } = true;

    /// <summary>Genre ids to link via ProductGenres.</summary>
    public List<int> GenreIds { get; set; } = [];

    /// <summary>Optional reason stored on the initial status history row.</summary>
    public string? StatusChangeReason { get; set; }
}
