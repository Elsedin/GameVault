namespace Market.Application.Modules.Catalog.ProductReviews.Queries.Summary;

public sealed class ProductRatingSummaryDto
{
    public int ProductId { get; init; }

    public decimal AverageRating { get; init; }

    public int ReviewCount { get; init; }
}
