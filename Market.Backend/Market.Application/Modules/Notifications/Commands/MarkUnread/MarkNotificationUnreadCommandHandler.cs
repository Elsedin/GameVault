namespace Market.Application.Modules.Notifications.Commands.MarkUnread;

public sealed class MarkNotificationUnreadCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<MarkNotificationUnreadCommand, Unit>
{
    public async Task<Unit> Handle(MarkNotificationUnreadCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var entity = await ctx.Notifications
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == userId, ct);

        if (entity is null)
        {
            throw new MarketNotFoundException($"Notifikacija (ID={request.Id}) nije pronađena.");
        }

        if (entity.IsRead)
        {
            entity.IsRead = false;
            entity.ReadAtUtc = null;
            await ctx.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }
}
