namespace Market.Application.Modules.Catalog.Products.Commands.Update;

public sealed class UpdateProductCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal PriceBam { get; set; }
    public required bool IsPublished { get; set; }
}
