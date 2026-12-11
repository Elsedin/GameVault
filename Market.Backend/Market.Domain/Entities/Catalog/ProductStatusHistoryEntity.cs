using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Catalog;

public class ProductStatusHistoryEntity : BaseEntity
{
    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public ProductStatus FromStatus { get; set; }

    public ProductStatus ToStatus { get; set; }

    public string Reason { get; set; } = string.Empty;

    public int ChangedByUserId { get; set; }

    public MarketUserEntity? ChangedByUser { get; set; }

    public DateTime ChangedAtUtc { get; set; }

    public static class Constraints
    {
        public const int ReasonMaxLength = 1000;
    }
}
