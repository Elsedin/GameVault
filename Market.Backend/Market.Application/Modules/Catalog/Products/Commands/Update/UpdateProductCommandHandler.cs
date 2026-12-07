namespace Market.Application.Modules.Catalog.Products.Commands.Update;

public sealed class UpdateProductCommandHandler(IAppDbContext ctx)
            : IRequestHandler<UpdateProductCommand, Unit>
{
    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var entity = await ctx.Products
            .Where(x => x.Id == request.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new MarketNotFoundException($"Proizvod (ID={request.Id}) nije pronađen.");

        var name = request.Name.Trim();
        var normalized = name.ToLower();
        if (await ctx.Products.AnyAsync(p => p.Id != request.Id && p.Name.ToLower() == normalized, ct))
            throw new MarketConflictException("Proizvod sa ovim nazivom već postoji.");

        entity.Name = name;
        entity.Description = request.Description?.Trim();
        entity.PriceBam = request.PriceBam;
        entity.IsPublished = request.IsPublished;
        if (request.IsPublished && entity.Status == ProductStatus.Draft)
            entity.Status = ProductStatus.Published;
        if (!request.IsPublished && entity.Status == ProductStatus.Published)
            entity.Status = ProductStatus.Suspended;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
