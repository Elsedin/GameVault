namespace Market.Application.Modules.Sales.CartItems.Commands.MoveToCart;

public sealed class MoveCartItemToCartCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
