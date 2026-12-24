namespace Market.Application.Modules.Sales.CartItems.Queries.List;

public sealed class ListCartItemsQueryDto
{
    public required int Id { get; init; }
    public required int ProductId { get; init; }
    public required string Name { get; init; }
    public required decimal Price { get; init; }
    public required int Quantity { get; init; }
    public required string? ImageUrl { get; init; }
    public required decimal LineTotal { get; init; }
    public required DateTime AddedAtUtc { get; init; }
}
