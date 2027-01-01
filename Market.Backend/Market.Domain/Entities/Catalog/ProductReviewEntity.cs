using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// One rating and comment per customer per product.
/// </summary>
public class ProductReviewEntity : BaseEntity
{
    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public int UserId { get; set; }

    public MarketUserEntity? User { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int MinRating = 1;
        public const int MaxRating = 5;
        public const int CommentMaxLength = 1000;
    }
}
