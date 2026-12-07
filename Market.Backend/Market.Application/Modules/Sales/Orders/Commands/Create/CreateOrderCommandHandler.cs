using Market.Domain.Entities.Sales;
using System.Globalization;

namespace Market.Application.Modules.Sales.Orders.Commands.Create;

public class CreateOrderCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateOrderCommand, int>
{
    public async Task<int> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var nowUtc = DateTime.UtcNow;
        var order = new OrderEntity
        {
            OrderNumber = GenerateOrderNumber(nowUtc),
            UserId = userId,
            OrderedAtUtc = nowUtc,
            Status = OrderStatusType.Draft,
            CurrencyCode = "BAM",
            ExchangeRateUsed = 1m,
            TotalAmount = 0m,
            TotalAmountBam = 0m,
            Note = request.Note
        };
        ctx.Orders.Add(order);

        List<int> productIds = request.Items.Select(ri => ri.ProductId).ToList();

        List<ProductEntity> products = await ctx.Products
            .Where(p => productIds.Contains(p.Id))
            .AsNoTracking()
            .ToListAsync(ct);

        Dictionary<int, ProductEntity> productsMap = products.ToDictionary(x => x.Id);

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

            var orderItem = new OrderItemEntity
            {
                Order = order,
                ProductId = item.ProductId,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.PriceBam,
                LineTotal = lineTotal
            };

            ctx.OrderItems.Add(orderItem);
            order.TotalAmount += lineTotal;
        }

        order.TotalAmountBam = order.TotalAmount;

        await ctx.SaveChangesAsync(ct);

        return order.Id;
    }

    private static string GenerateOrderNumber(DateTime nowUtc)
    {
        var random = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return string.Create(CultureInfo.InvariantCulture, $"ORD-{nowUtc:yyyyMMdd}-{random}");
    }

    private static decimal RoundMoney(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
