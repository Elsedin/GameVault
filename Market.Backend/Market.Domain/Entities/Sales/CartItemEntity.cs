using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// One cart row per user and product. <see cref="IsSavedForLater"/> marks a saved item on that same row.
/// </summary>
public class CartItemEntity : BaseEntity
{
    public int UserId { get; set; }

    public MarketUserEntity? User { get; set; }

    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public int Quantity { get; set; }

    public bool IsSavedForLater { get; set; }

    public DateTime AddedAtUtc { get; set; }
}
