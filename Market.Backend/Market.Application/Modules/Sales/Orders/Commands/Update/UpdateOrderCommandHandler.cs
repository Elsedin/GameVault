using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Update;

public class UpdateOrderCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ICurrencyConverter currencyConverter)
    : IRequestHandler<UpdateOrderCommand, int>
{
    public async Task<int> Handle(UpdateOrderCommand request, CancellationToken ct)
    {
        // Input format (items not empty, quantities, duplicates) is checked by UpdateOrderCommandValidator.

        #region Querying existing order and set basic properties
        var q = ctx.Orders
            .Where(x => x.Id == request.Id);

        if (!currentUser.IsAdmin)
        {
            q = q.Where(x => x.UserId == currentUser.UserId);
        }

        var order = await q
            .FirstOrDefaultAsync(ct);

        if (order is null)
            throw new MarketNotFoundException($"Narudžba (ID={request.Id}) nije pronađena.");

        if (order.Status != OrderStatusType.Draft)
            throw new MarketBusinessRuleException("order.update.notDraft",
                $"Narudžba {order.OrderNumber} se ne može mijenjati jer nije u statusu Draft.");

        order.Note = request.Note;
        order.TotalAmountBam = 0m;
        #endregion

        #region Query existing order items

        List<OrderItemEntity> exisingOrderItems = await ctx.OrderItems
                   .Where(oi => oi.OrderId == order.Id)
                   //.AsNoTracking() // must not be AsNoTracking because the order items are updated
                   .ToListAsync(ct); // one SQL query for every item is acceptable

        Dictionary<int, OrderItemEntity> exisingOrderItemsMap = exisingOrderItems.ToDictionary(x => x.Id); //mapa postojecih itema po ID-u

        #endregion

        #region Delete order items that are not in the API request

        var itemsToDelete = exisingOrderItems
            .Where(oi => request.Items.All(ri => ri.Id != oi.Id))
            .ToList();

        ctx.OrderItems.RemoveRange(itemsToDelete);

        #endregion

        #region Load products from database and prepare a map
        // Collect the ids of the products being ordered.
        List<int> productIds = request.Items.Select(ri => ri.ProductId).ToList(); // a HashSet is unnecessary because the filter runs in the database

        List<ProductEntity> products = await ctx.Products
            .Where(p => productIds.Contains(p.Id)) // load only the products that appear in request.Items
            .AsNoTracking()
            .ToListAsync(ct);

        Dictionary<int, ProductEntity> productsMap = products.ToDictionary(x => x.Id);
        #endregion

        #region Querying existing or create order items and calculate totals

        foreach (var item in request.Items)
        {
            ProductEntity? product = productsMap.GetValueOrDefault(item.ProductId);

            if (product is null)
            {
                throw new MarketNotFoundException($"Proizvod (ID={item.ProductId}) nije pronađen.");
            }

            if (!product.IsPublished)
            {
                throw new MarketBusinessRuleException("order.product.disabled",
                    $"Proizvod {product.Name} nije objavljen i ne može se naručiti.");
            }

            decimal lineTotal = RoundMoney(product.PriceBam * item.Quantity);
            OrderItemEntity? orderItem = null;

            if (item.Id == 0)
            {
                orderItem = new OrderItemEntity
                {
                    Order = order,
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = product.PriceBam,
                    LineTotal = lineTotal
                };

                ctx.OrderItems.Add(orderItem);
            }
            else
            {
                orderItem = exisingOrderItemsMap.GetValueOrDefault(item.Id);

                if (orderItem is null)
                {
                    throw new MarketNotFoundException($"Stavka narudžbe (ID={item.Id}) nije pronađena u narudžbi (ID={order.Id}).");
                }

                orderItem.ProductId = item.ProductId;
                orderItem.ProductName = product.Name;
                orderItem.Quantity = item.Quantity;
                orderItem.UnitPrice = product.PriceBam;
                orderItem.LineTotal = lineTotal;
            }

            order.TotalAmountBam += lineTotal;
        }

        await OrderCurrencyRules.ApplyCurrencyAsync(order, order.CurrencyCode, currencyConverter, ct);
        #endregion

        await ctx.SaveChangesAsync(ct);

        return order.Id;
    }
    private static decimal RoundMoney(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}