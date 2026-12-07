namespace Market.Application.Modules.Catalog.Products.Commands.Create;

public class CreateProductCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var normalized = name.ToLower();
        if (await ctx.Products.AnyAsync(p => p.Name.ToLower() == normalized, ct))
        {
            throw new MarketConflictException("Proizvod sa ovim nazivom već postoji.");
        }

        var product = new ProductEntity
        {
            Name = name,
            Description = request.Description?.Trim(),
            PriceBam = request.PriceBam,
            IsPublished = request.IsPublished,
            Status = request.IsPublished ? ProductStatus.Published : ProductStatus.Draft
        };

        ctx.Products.Add(product);
        await ctx.SaveChangesAsync(ct);

        return product.Id;
    }
}
