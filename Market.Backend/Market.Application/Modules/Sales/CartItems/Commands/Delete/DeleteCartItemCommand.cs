namespace Market.Application.Modules.Sales.CartItems.Commands.Delete;

public sealed class DeleteCartItemCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
