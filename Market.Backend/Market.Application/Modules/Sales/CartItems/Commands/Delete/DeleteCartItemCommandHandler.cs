using Market.Application.Modules.Sales.CartItems;

namespace Market.Application.Modules.Sales.CartItems.Commands.Delete;

public sealed class DeleteCartItemCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteCartItemCommand, Unit>
{
    public async Task<Unit> Handle(DeleteCartItemCommand request, CancellationToken ct)
    {
        var userId = CartItemRules.RequireUserId(currentUser);

        var item = await ctx.CartItems
            .FirstOrDefaultAsync(
                x => x.Id == request.Id && x.UserId == userId && !x.IsSavedForLater,
                ct);

        if (item is null)
            throw new MarketNotFoundException($"Cart item (ID={request.Id}) was not found.");

        ctx.CartItems.Remove(item);
        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
