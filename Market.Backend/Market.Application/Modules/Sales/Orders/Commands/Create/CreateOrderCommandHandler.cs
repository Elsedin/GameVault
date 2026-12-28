using Market.Domain.Entities.Sales;
using System.Globalization;

namespace Market.Application.Modules.Sales.Orders.Commands.Create;

public class CreateOrderCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ICurrencyConverter currencyConverter)
    : IRequestHandler<CreateOrderCommand, int>
{
    public async Task<int> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        List<CartItemEntity> cartItems = await ctx.CartItems
            .Include(x => x.Product)
            .Where(x => x.UserId == userId && !x.IsSavedForLater)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        if (cartItems.Count == 0)
        {
            throw new MarketBusinessRuleException("order.cart.empty",
                "Korpa je prazna. Dodajte proizvode prije narudžbe.");
        }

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

        foreach (var cartItem in cartItems)
        {
            ProductEntity product = cartItem.Product
                ?? throw new MarketNotFoundException($"Proizvod (ID={cartItem.ProductId}) nije pronađen.");

            if (!product.IsPublished)
            {
                throw new MarketBusinessRuleException("order.product.disabled",
                    $"Proizvod {product.Name} nije objavljen i ne može se naručiti.");
            }

            decimal lineTotal = RoundMoney(product.PriceBam * cartItem.Quantity);

            var orderItem = new OrderItemEntity
            {
                Order = order,
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = cartItem.Quantity,
                UnitPrice = product.PriceBam,
                LineTotal = lineTotal
            };

            ctx.OrderItems.Add(orderItem);
            order.TotalAmountBam += lineTotal;
        }

        await OrderCurrencyRules.ApplyCurrencyAsync(order, request.CurrencyCode, currencyConverter, ct);

        ctx.CartItems.RemoveRange(cartItems);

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
