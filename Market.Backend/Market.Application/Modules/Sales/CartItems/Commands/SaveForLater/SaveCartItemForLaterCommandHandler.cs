using Market.Application.Modules.Sales.CartItems;

namespace Market.Application.Modules.Sales.CartItems.Commands.SaveForLater;

public sealed class SaveCartItemForLaterCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<SaveCartItemForLaterCommand, Unit>
{
    public async Task<Unit> Handle(SaveCartItemForLaterCommand request, CancellationToken ct)
    {
        var userId = CartItemRules.RequireUserId(currentUser);

        var item = await ctx.CartItems
            .FirstOrDefaultAsync(
                x => x.Id == request.Id && x.UserId == userId && !x.IsSavedForLater,
                ct);

        if (item is null)
            throw new MarketNotFoundException($"Cart item (ID={request.Id}) was not found.");

        item.IsSavedForLater = true;
        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
