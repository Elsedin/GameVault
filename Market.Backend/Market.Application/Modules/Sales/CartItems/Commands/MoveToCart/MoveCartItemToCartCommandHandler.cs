using Market.Application.Modules.Sales.CartItems;

namespace Market.Application.Modules.Sales.CartItems.Commands.MoveToCart;

public sealed class MoveCartItemToCartCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<MoveCartItemToCartCommand, Unit>
{
    public async Task<Unit> Handle(MoveCartItemToCartCommand request, CancellationToken ct)
    {
        var userId = CartItemRules.RequireUserId(currentUser);

        var item = await ctx.CartItems
            .FirstOrDefaultAsync(
                x => x.Id == request.Id && x.UserId == userId && x.IsSavedForLater,
                ct);

        if (item is null)
            throw new MarketNotFoundException($"Saved cart item (ID={request.Id}) was not found.");

        var product = await ctx.Products
            .AsNoTracking()
            .Where(p => p.Id == item.ProductId)
            .Select(p => new { p.Name, p.IsPublished })
            .FirstOrDefaultAsync(ct);

        if (product is null)
            throw new MarketNotFoundException($"Product (ID={item.ProductId}) was not found.");

        if (!product.IsPublished)
        {
            throw new MarketBusinessRuleException(
                "cart.product.unpublished",
                $"Product {product.Name} is not published and cannot be moved back to the cart.");
        }

        item.IsSavedForLater = false;
        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
