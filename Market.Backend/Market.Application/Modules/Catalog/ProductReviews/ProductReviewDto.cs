namespace Market.Application.Modules.Catalog.ProductReviews;

public sealed class ProductReviewDto
{
    public int Id { get; init; }

    public int ProductId { get; init; }

    public int UserId { get; init; }

    public string CustomerName { get; init; } = string.Empty;

    public int Rating { get; init; }

    public string Comment { get; init; } = string.Empty;

    public DateTime CreatedAtUtc { get; init; }

    public DateTime? ModifiedAtUtc { get; init; }

    /// <summary>Last change of the review: <see cref="ModifiedAtUtc"/> when the customer updated it, otherwise <see cref="CreatedAtUtc"/>.</summary>
    public DateTime ReviewedAtUtc { get; init; }
}
