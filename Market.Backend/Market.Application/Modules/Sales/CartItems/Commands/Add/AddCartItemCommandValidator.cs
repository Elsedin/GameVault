using Market.Application.Modules.Sales.CartItems;

namespace Market.Application.Modules.Sales.CartItems.Commands.Add;

public sealed class AddCartItemCommandValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product is required.");

        RuleFor(x => x.Quantity)
            .InclusiveBetween(CartItemRules.MinQuantity, CartItemRules.MaxQuantity)
            .WithMessage("Quantity must be between 1 and 999.");
    }
}
