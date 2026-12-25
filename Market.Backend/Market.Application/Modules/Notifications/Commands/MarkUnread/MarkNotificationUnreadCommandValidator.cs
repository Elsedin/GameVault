namespace Market.Application.Modules.Notifications.Commands.MarkUnread;

public sealed class MarkNotificationUnreadCommandValidator : AbstractValidator<MarkNotificationUnreadCommand>
{
    public MarkNotificationUnreadCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
