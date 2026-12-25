namespace Market.Application.Modules.Notifications.Commands.MarkRead;

public sealed class MarkNotificationReadCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<MarkNotificationReadCommand, Unit>
{
    public async Task<Unit> Handle(MarkNotificationReadCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var entity = await ctx.Notifications
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == userId, ct);

        if (entity is null)
        {
            throw new MarketNotFoundException($"Notifikacija (ID={request.Id}) nije pronađena.");
        }

        if (!entity.IsRead)
        {
            entity.IsRead = true;
            entity.ReadAtUtc = DateTime.UtcNow;
            await ctx.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }
}
