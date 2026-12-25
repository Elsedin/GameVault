namespace Market.Application.Modules.Sales.CartItems.Commands.MoveToCart;

public sealed class MoveCartItemToCartCommandValidator : AbstractValidator<MoveCartItemToCartCommand>
{
    public MoveCartItemToCartCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
