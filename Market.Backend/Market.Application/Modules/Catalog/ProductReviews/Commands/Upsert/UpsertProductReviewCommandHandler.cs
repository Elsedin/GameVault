namespace Market.Application.Modules.Catalog.ProductReviews.Commands.Upsert;

public sealed class UpsertProductReviewCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<UpsertProductReviewCommand, ProductReviewDto>
{
    public async Task<ProductReviewDto> Handle(UpsertProductReviewCommand request, CancellationToken ct)
    {
        var userId = ProductReviewRules.RequireUserId(currentUser);

        var product = await ctx.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, ct)
            ?? throw new MarketNotFoundException($"Product (ID={request.ProductId}) was not found.");

        if (!await ProductReviewRules.HasPaidPurchaseAsync(ctx, userId, product.Id, ct))
        {
            throw new MarketBusinessRuleException(
                ProductReviewRules.PaidPurchaseRequiredCode,
                "Only a customer who paid for this game can leave a review.");
        }

        var comment = request.Comment.Trim();
        var existing = await ctx.ProductReviews
            .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == product.Id, ct);

        if (existing is not null)
        {
            existing.Rating = request.Rating;
            existing.Comment = comment;
            await ctx.SaveChangesAsync(ct);
            return await LoadDtoAsync(existing.Id, ct);
        }

        var review = new ProductReviewEntity
        {
            ProductId = product.Id,
            UserId = userId,
            Rating = request.Rating,
            Comment = comment
        };

        ctx.ProductReviews.Add(review);
        await ctx.SaveChangesAsync(ct);
        return await LoadDtoAsync(review.Id, ct);
    }

    private async Task<ProductReviewDto> LoadDtoAsync(int id, CancellationToken ct)
    {
        return await ProductReviewRules.Project(ctx.ProductReviews.AsNoTracking().Where(r => r.Id == id))
            .FirstAsync(ct);
    }
}
