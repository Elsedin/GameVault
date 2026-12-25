namespace Market.Application.Modules.Sales.CartItems.Commands.SaveForLater;

public sealed class SaveCartItemForLaterCommandValidator : AbstractValidator<SaveCartItemForLaterCommand>
{
    public SaveCartItemForLaterCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
