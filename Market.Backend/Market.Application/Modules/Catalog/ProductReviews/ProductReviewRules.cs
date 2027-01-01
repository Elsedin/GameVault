using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Catalog.ProductReviews;

internal static class ProductReviewRules
{
    public const string PaidPurchaseRequiredCode = "review.purchase.required";

    public static int RequireUserId(IAppCurrentUser currentUser)
    {
        return currentUser.UserId
            ?? throw new MarketUnauthorizedException("User is not signed in.");
    }

    /// <summary>
    /// A review is allowed only when this customer has a Paid order that contains the product.
    /// Refunded, unpaid, cancelled and another customer's orders do not qualify.
    /// </summary>
    public static Task<bool> HasPaidPurchaseAsync(
        IAppDbContext ctx,
        int userId,
        int productId,
        CancellationToken ct)
    {
        return ctx.OrderItems.AnyAsync(
            item => item.ProductId == productId
                    && item.Order != null
                    && item.Order.UserId == userId
                    && item.Order.Status == OrderStatusType.Paid,
            ct);
    }

    public static async Task<ProductEntity> RequireVisibleProductAsync(
        IAppDbContext ctx,
        IAppCurrentUser currentUser,
        int productId,
        CancellationToken ct)
    {
        var product = await ctx.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId, ct)
            ?? throw new MarketNotFoundException($"Product (ID={productId}) was not found.");

        if (!currentUser.IsAdmin && !product.IsPublished)
            throw new MarketNotFoundException($"Product (ID={productId}) was not found.");

        return product;
    }

    public static IQueryable<ProductReviewDto> Project(IQueryable<ProductReviewEntity> query)
    {
        return query.Select(r => new ProductReviewDto
        {
            Id = r.Id,
            ProductId = r.ProductId,
            UserId = r.UserId,
            CustomerName = r.User != null
                ? (r.User.Firstname + " " + r.User.Lastname).Trim()
                : string.Empty,
            Rating = r.Rating,
            Comment = r.Comment,
            CreatedAtUtc = r.CreatedAtUtc,
            ModifiedAtUtc = r.ModifiedAtUtc,
            ReviewedAtUtc = r.ModifiedAtUtc ?? r.CreatedAtUtc
        });
    }
}
