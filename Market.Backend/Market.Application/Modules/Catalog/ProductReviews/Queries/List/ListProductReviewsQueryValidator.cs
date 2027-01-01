namespace Market.Application.Modules.Catalog.ProductReviews.Queries.List;

public sealed class ListProductReviewsQueryValidator : AbstractValidator<ListProductReviewsQuery>
{
    public ListProductReviewsQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product is required.");
    }
}
