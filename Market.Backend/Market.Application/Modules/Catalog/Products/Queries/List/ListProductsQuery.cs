namespace Market.Application.Modules.Catalog.Products.Queries.List;

public sealed class ListProductsQuery : BasePagedQuery<ListProductsQueryDto>
{
    /// <summary>
    /// Search by product name, description, genre, publisher, or developer studio. (optional)
    /// SQL Server uses Full-Text Search; integration tests fall back to contains matching.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>Only products linked to this genre. (optional)</summary>
    public int? GenreId { get; init; }
}
