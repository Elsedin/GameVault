namespace Market.Application.Modules.Notifications.Queries.UnreadCount;

public sealed class GetUnreadNotificationCountQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetUnreadNotificationCountQuery, GetUnreadNotificationCountQueryDto>
{
    public async Task<GetUnreadNotificationCountQueryDto> Handle(
        GetUnreadNotificationCountQuery request,
        CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var count = await ctx.Notifications
            .AsNoTracking()
            .CountAsync(x => x.UserId == userId && !x.IsRead, ct);

        return new GetUnreadNotificationCountQueryDto { Count = count };
    }
}
