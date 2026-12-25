namespace Market.Application.Modules.Sales.CartItems.Commands.Delete;

public sealed class DeleteCartItemCommandValidator : AbstractValidator<DeleteCartItemCommand>
{
    public DeleteCartItemCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
