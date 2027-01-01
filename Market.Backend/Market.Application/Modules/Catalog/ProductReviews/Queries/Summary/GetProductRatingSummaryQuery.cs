namespace Market.Application.Modules.Catalog.ProductReviews.Queries.Summary;

public sealed class GetProductRatingSummaryQuery : IRequest<ProductRatingSummaryDto>
{
    public int ProductId { get; set; }
}
