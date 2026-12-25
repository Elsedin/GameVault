namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListNotificationsQuery, PageResult<ListNotificationsQueryDto>>
{
    public async Task<PageResult<ListNotificationsQueryDto>> Handle(
        ListNotificationsQuery request,
        CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var q = ctx.Notifications
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        if (request.IsRead is bool isRead)
        {
            q = q.Where(x => x.IsRead == isRead);
        }

        var projectedQuery = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListNotificationsQueryDto
            {
                Id = x.Id,
                Title = x.Title,
                Body = x.Body,
                Type = x.Type,
                RelatedEntityType = x.RelatedEntityType,
                RelatedEntityId = x.RelatedEntityId,
                IsRead = x.IsRead,
                ReadAtUtc = x.ReadAtUtc,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListNotificationsQueryDto>.FromQueryableAsync(
            projectedQuery, request.Paging, ct);
    }
}
