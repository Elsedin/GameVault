namespace Market.Application.Modules.Catalog.ProductReviews.Queries.List;

public sealed class ListProductReviewsQuery : BasePagedQuery<ProductReviewDto>
{
    public int ProductId { get; set; }
}
