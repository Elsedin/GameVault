namespace Market.Application.Modules.Sales.CartItems.Commands.Update;

public sealed class UpdateCartItemCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public int Quantity { get; set; }
}
