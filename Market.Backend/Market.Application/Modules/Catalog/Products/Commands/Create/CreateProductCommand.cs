namespace Market.Application.Modules.Catalog.Products.Commands.Create;

public class CreateProductCommand : IRequest<int>
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal PriceBam { get; set; }

    /// <summary>
    /// New products are published unless the client sends <c>false</c>.
    /// </summary>
    public bool IsPublished { get; set; } = true;
}
