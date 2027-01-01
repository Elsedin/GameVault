using Market.Application.Modules.Catalog.ProductReviews;

namespace Market.Application.Modules.Catalog.ProductReviews.Commands.Upsert;

public sealed class UpsertProductReviewCommand : IRequest<ProductReviewDto>
{
    public int ProductId { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;
}
