using Market.Application.Modules.Catalog.ProductReviews.Commands.Upsert;
using Market.Application.Modules.Catalog.ProductReviews.Queries.List;
using Market.Application.Modules.Catalog.ProductReviews.Queries.Summary;

namespace Market.Tests.ProductReviewTests.UnitTests;

public class UpsertProductReviewCommandValidatorUnitTests
{
    private readonly UpsertProductReviewCommandValidator _validator = new();

    [Fact]
    public void Validator_RatingAndComment_IsValid()
    {
        var result = _validator.Validate(new UpsertProductReviewCommand
        {
            ProductId = 5,
            Rating = 4,
            Comment = "Great game."
        });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Validator_RatingOutsideOneToFive_IsInvalid(int rating)
    {
        var result = _validator.Validate(new UpsertProductReviewCommand
        {
            ProductId = 5,
            Rating = rating,
            Comment = "Great game."
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Rating");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validator_EmptyComment_IsInvalid(string comment)
    {
        var result = _validator.Validate(new UpsertProductReviewCommand
        {
            ProductId = 5,
            Rating = 5,
            Comment = comment
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Comment");
    }

    [Fact]
    public void ListValidator_NonPositiveProductId_IsInvalid()
    {
        var result = new ListProductReviewsQueryValidator().Validate(new ListProductReviewsQuery { ProductId = 0 });

        Assert.Contains(result.Errors, e => e.PropertyName == "ProductId");
    }

    [Fact]
    public void SummaryValidator_NonPositiveProductId_IsInvalid()
    {
        var result = new GetProductRatingSummaryQueryValidator().Validate(new GetProductRatingSummaryQuery { ProductId = 0 });

        Assert.Contains(result.Errors, e => e.PropertyName == "ProductId");
    }
}
