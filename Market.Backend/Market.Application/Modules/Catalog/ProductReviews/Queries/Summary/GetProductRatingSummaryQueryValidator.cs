namespace Market.Application.Modules.Catalog.ProductReviews.Queries.Summary;

public sealed class GetProductRatingSummaryQueryValidator : AbstractValidator<GetProductRatingSummaryQuery>
{
    public GetProductRatingSummaryQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product is required.");
    }
}
