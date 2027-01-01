namespace Market.Application.Modules.Catalog.ProductReviews.Queries.GetMine;

public sealed class GetMyProductReviewQueryValidator : AbstractValidator<GetMyProductReviewQuery>
{
    public GetMyProductReviewQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product is required.");
    }
}
