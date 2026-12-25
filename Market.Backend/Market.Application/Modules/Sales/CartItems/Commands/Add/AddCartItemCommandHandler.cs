using Market.Application.Modules.Sales.CartItems;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.CartItems.Commands.Add;

public sealed class AddCartItemCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider clock)
    : IRequestHandler<AddCartItemCommand, int>
{
    public async Task<int> Handle(AddCartItemCommand request, CancellationToken ct)
    {
        var userId = CartItemRules.RequireUserId(currentUser);

        var product = await ctx.Products
            .AsNoTracking()
            .Where(p => p.Id == request.ProductId)
            .Select(p => new { p.Id, p.Name, p.IsPublished })
            .FirstOrDefaultAsync(ct);

        if (product is null)
            throw new MarketNotFoundException($"Product (ID={request.ProductId}) was not found.");

        if (!product.IsPublished)
        {
            throw new MarketBusinessRuleException(
                "cart.product.unpublished",
                $"Product {product.Name} is not published and cannot be added to the cart.");
        }

        var existing = await ctx.CartItems
            .FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == request.ProductId, ct);

        if (existing is not null)
        {
            var quantity = existing.IsSavedForLater
                ? request.Quantity
                : existing.Quantity + request.Quantity;

            if (quantity > CartItemRules.MaxQuantity)
            {
                throw new MarketBusinessRuleException(
                    "cart.quantity.max",
                    "Cart quantity cannot be greater than 999.");
            }

            existing.Quantity = quantity;
            existing.IsSavedForLater = false;
            await ctx.SaveChangesAsync(ct);
            return existing.Id;
        }

        var item = new CartItemEntity
        {
            UserId = userId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            IsSavedForLater = false,
            AddedAtUtc = clock.GetUtcNow().UtcDateTime
        };

        ctx.CartItems.Add(item);
        await ctx.SaveChangesAsync(ct);
        return item.Id;
    }
}
