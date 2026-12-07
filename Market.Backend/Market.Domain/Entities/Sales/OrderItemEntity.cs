using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// One line of an order. <see cref="ProductName"/> is a snapshot taken when the line is created.
/// </summary>
public class OrderItemEntity : BaseEntity
{
    public int OrderId { get; set; }

    public required OrderEntity? Order { get; set; }

    public required int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public required string ProductName { get; set; }

    public required int Quantity { get; set; }

    public required decimal UnitPrice { get; set; }

    public required decimal LineTotal { get; set; }
}
