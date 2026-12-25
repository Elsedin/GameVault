namespace Market.Application.Modules.Notifications.Commands.MarkRead;

public sealed class MarkNotificationReadCommandValidator : AbstractValidator<MarkNotificationReadCommand>
{
    public MarkNotificationReadCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
