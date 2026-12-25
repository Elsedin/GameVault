namespace Market.Application.Modules.Notifications.Commands.MarkRead;

public sealed class MarkNotificationReadCommand : IRequest<Unit>
{
    public int Id { get; set; }
}
