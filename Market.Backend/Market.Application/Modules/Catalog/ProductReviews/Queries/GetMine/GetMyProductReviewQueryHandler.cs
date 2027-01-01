namespace Market.Application.Modules.Catalog.ProductReviews.Queries.GetMine;

public sealed class GetMyProductReviewQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<GetMyProductReviewQuery, ProductReviewDto?>
{
    public async Task<ProductReviewDto?> Handle(GetMyProductReviewQuery request, CancellationToken ct)
    {
        var userId = ProductReviewRules.RequireUserId(currentUser);

        var productExists = await ctx.Products.AnyAsync(p => p.Id == request.ProductId, ct);
        if (!productExists)
            throw new MarketNotFoundException($"Product (ID={request.ProductId}) was not found.");

        return await ProductReviewRules.Project(
                ctx.ProductReviews.AsNoTracking()
                    .Where(r => r.ProductId == request.ProductId && r.UserId == userId))
            .FirstOrDefaultAsync(ct);
    }
}
