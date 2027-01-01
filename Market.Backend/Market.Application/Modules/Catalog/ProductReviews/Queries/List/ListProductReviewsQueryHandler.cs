namespace Market.Application.Modules.Catalog.ProductReviews.Queries.List;

public sealed class ListProductReviewsQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<ListProductReviewsQuery, PageResult<ProductReviewDto>>
{
    public async Task<PageResult<ProductReviewDto>> Handle(ListProductReviewsQuery request, CancellationToken ct)
    {
        await ProductReviewRules.RequireVisibleProductAsync(ctx, currentUser, request.ProductId, ct);

        var projected = ProductReviewRules.Project(
                ctx.ProductReviews.AsNoTracking().Where(r => r.ProductId == request.ProductId))
            .OrderByDescending(r => r.ReviewedAtUtc)
            .ThenByDescending(r => r.Id);

        return await PageResult<ProductReviewDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
