namespace Market.Application.Modules.Sales.CartItems.Commands.Add;

public sealed class AddCartItemCommand : IRequest<int>
{
    public int ProductId { get; set; }

    public int Quantity { get; set; } = 1;
}
