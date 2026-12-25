namespace Market.Application.Modules.Notifications;

internal static class NotificationWriter
{
    public static async Task NotifyAdminsAsync(
        IAppDbContext ctx,
        NotificationType type,
        string title,
        string body,
        string relatedEntityType,
        int relatedEntityId,
        CancellationToken ct)
    {
        var adminIds = await ctx.Users
            .Where(u => u.IsAdmin && u.IsEnabled)
            .Select(u => u.Id)
            .ToListAsync(ct);

        foreach (var adminId in adminIds)
        {
            ctx.Notifications.Add(new NotificationEntity
            {
                UserId = adminId,
                Title = Truncate(title, NotificationEntity.Constraints.TitleMaxLength),
                Body = Truncate(body, NotificationEntity.Constraints.BodyMaxLength),
                Type = type,
                RelatedEntityType = relatedEntityType,
                RelatedEntityId = relatedEntityId,
                IsRead = false
            });
        }
    }

    private static string Truncate(string value, int maxLength)
    {
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
