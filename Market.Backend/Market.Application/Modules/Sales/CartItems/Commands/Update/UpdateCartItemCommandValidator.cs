using Market.Application.Modules.Sales.CartItems;

namespace Market.Application.Modules.Sales.CartItems.Commands.Update;

public sealed class UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Quantity)
            .InclusiveBetween(CartItemRules.MinQuantity, CartItemRules.MaxQuantity)
            .WithMessage("Quantity must be between 1 and 999.");
    }
}
