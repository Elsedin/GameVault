namespace Market.Application.Modules.Catalog.ProductReviews.Queries.Summary;

public sealed class GetProductRatingSummaryQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<GetProductRatingSummaryQuery, ProductRatingSummaryDto>
{
    public async Task<ProductRatingSummaryDto> Handle(GetProductRatingSummaryQuery request, CancellationToken ct)
    {
        await ProductReviewRules.RequireVisibleProductAsync(ctx, currentUser, request.ProductId, ct);

        var ratings = ctx.ProductReviews
            .AsNoTracking()
            .Where(r => r.ProductId == request.ProductId)
            .Select(r => r.Rating);

        var count = await ratings.CountAsync(ct);
        var average = count == 0
            ? 0m
            : Math.Round((decimal)await ratings.AverageAsync(ct), 2, MidpointRounding.AwayFromZero);

        return new ProductRatingSummaryDto
        {
            ProductId = request.ProductId,
            AverageRating = average,
            ReviewCount = count
        };
    }
}
