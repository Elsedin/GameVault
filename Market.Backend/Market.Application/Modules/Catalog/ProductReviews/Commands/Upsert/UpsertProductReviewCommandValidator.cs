namespace Market.Application.Modules.Catalog.ProductReviews.Commands.Upsert;

public sealed class UpsertProductReviewCommandValidator : AbstractValidator<UpsertProductReviewCommand>
{
    public UpsertProductReviewCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product is required.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(ProductReviewEntity.Constraints.MinRating, ProductReviewEntity.Constraints.MaxRating)
            .WithMessage("Rating must be between 1 and 5.");

        RuleFor(x => x.Comment)
            .NotEmpty()
            .WithMessage("Comment is required.")
            .MaximumLength(ProductReviewEntity.Constraints.CommentMaxLength);
    }
}
