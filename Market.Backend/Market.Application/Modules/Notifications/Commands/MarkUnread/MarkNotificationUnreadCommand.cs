namespace Market.Application.Modules.Notifications.Commands.MarkUnread;

public sealed class MarkNotificationUnreadCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
