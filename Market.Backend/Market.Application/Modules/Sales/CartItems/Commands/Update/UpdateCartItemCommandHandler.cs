using Market.Application.Modules.Sales.CartItems;

namespace Market.Application.Modules.Sales.CartItems.Commands.Update;

public sealed class UpdateCartItemCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateCartItemCommand, Unit>
{
    public async Task<Unit> Handle(UpdateCartItemCommand request, CancellationToken ct)
    {
        var userId = CartItemRules.RequireUserId(currentUser);

        var item = await ctx.CartItems
            .FirstOrDefaultAsync(
                x => x.Id == request.Id && x.UserId == userId && !x.IsSavedForLater,
                ct);

        if (item is null)
            throw new MarketNotFoundException($"Cart item (ID={request.Id}) was not found.");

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
                $"Product {product.Name} is not published and cannot stay in the cart.");
        }

        item.Quantity = request.Quantity;
        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
