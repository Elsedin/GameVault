namespace Market.Application.Modules.Catalog.ProductReviews.Queries.GetMine;

public sealed class GetMyProductReviewQuery : IRequest<ProductReviewDto?>
{
    public int ProductId { get; set; }
}
