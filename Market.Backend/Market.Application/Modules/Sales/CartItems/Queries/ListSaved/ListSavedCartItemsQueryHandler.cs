using Market.Application.Modules.Sales.CartItems;
using Market.Application.Modules.Sales.CartItems.Queries.List;

namespace Market.Application.Modules.Sales.CartItems.Queries.ListSaved;

public sealed class ListSavedCartItemsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListSavedCartItemsQuery, List<ListCartItemsQueryDto>>
{
    public async Task<List<ListCartItemsQueryDto>> Handle(ListSavedCartItemsQuery request, CancellationToken ct)
    {
        var userId = CartItemRules.RequireUserId(currentUser);

        var rows = await ctx.CartItems
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.IsSavedForLater && x.Product != null)
            .OrderBy(x => x.AddedAtUtc)
            .ThenBy(x => x.Id)
            .Select(x => new
            {
                x.Id,
                x.ProductId,
                Name = x.Product!.Name,
                Price = x.Product.PriceBam,
                x.Quantity,
                ImageUrl = x.Product.CoverImagePath,
                x.AddedAtUtc
            })
            .ToListAsync(ct);

        return rows
            .Select(x => new ListCartItemsQueryDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                Name = x.Name,
                Price = x.Price,
                Quantity = x.Quantity,
                ImageUrl = x.ImageUrl,
                LineTotal = CartItemRules.LineTotal(x.Price, x.Quantity),
                AddedAtUtc = x.AddedAtUtc
            })
            .ToList();
    }
}
