namespace Market.Application.Modules.Sales.CartItems.Commands.SaveForLater;

public sealed class SaveCartItemForLaterCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
