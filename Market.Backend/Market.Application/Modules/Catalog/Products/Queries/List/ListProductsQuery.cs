namespace Market.Application.Modules.Catalog.Products.Queries.List;

public sealed class ListProductsQuery : BasePagedQuery<ListProductsQueryDto>
{
    /// <summary>Search by product name (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only products linked to this genre. (optional)</summary>
    public int? GenreId { get; init; }
}
