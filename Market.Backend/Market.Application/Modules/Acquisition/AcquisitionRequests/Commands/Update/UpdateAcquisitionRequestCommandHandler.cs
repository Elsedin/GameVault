namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Update;

public sealed class UpdateAcquisitionRequestCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateAcquisitionRequestCommand, Unit>
{
    public async Task<Unit> Handle(UpdateAcquisitionRequestCommand request, CancellationToken ct)
    {
        var entity = await ctx.AcquisitionRequests
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
        {
            throw new MarketNotFoundException($"Zahtjev za nabavku (ID={request.Id}) nije pronađen.");
        }

        if (entity.Status != AcquisitionRequestStatus.Draft)
        {
            throw new MarketBusinessRuleException(
                "acquisitionRequest.update.notDraft",
                $"Zahtjev {entity.RequestNumber} se može mijenjati samo dok je Draft.");
        }

        await ValidateLookupsAsync(request, ct);

        entity.ProposedProductName = request.ProposedProductName.Trim();
        entity.Description = request.Description?.Trim();
        entity.ReleaseDate = request.ReleaseDate;
        entity.PublisherId = request.PublisherId;
        entity.DeveloperStudioId = request.DeveloperStudioId;
        entity.SupplierId = request.SupplierId;
        entity.ProposedLicenseQty = request.ProposedLicenseQty;
        entity.EstimatedCostBam = request.EstimatedCostBam;
        entity.ModifiedAtUtc = DateTime.UtcNow;

        ReplaceItems(entity, request.Items);

        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }

    private async Task ValidateLookupsAsync(UpdateAcquisitionRequestCommand request, CancellationToken ct)
    {
        if (request.PublisherId is int publisherId &&
            !await ctx.Publishers.AnyAsync(p => p.Id == publisherId, ct))
        {
            throw new MarketNotFoundException($"Izdavač (ID={publisherId}) nije pronađen.");
        }

        if (request.DeveloperStudioId is int studioId &&
            !await ctx.DeveloperStudios.AnyAsync(s => s.Id == studioId, ct))
        {
            throw new MarketNotFoundException($"Studio (ID={studioId}) nije pronađen.");
        }

        if (request.SupplierId is int supplierId &&
            !await ctx.Suppliers.AnyAsync(s => s.Id == supplierId, ct))
        {
            throw new MarketNotFoundException($"Dobavljač (ID={supplierId}) nije pronađen.");
        }

        var productIds = request.Items
            .Where(i => i.ProductId.HasValue)
            .Select(i => i.ProductId!.Value)
            .Distinct()
            .ToList();

        if (productIds.Count == 0)
        {
            return;
        }

        var existingCount = await ctx.Products.CountAsync(p => productIds.Contains(p.Id), ct);
        if (existingCount != productIds.Count)
        {
            throw new MarketNotFoundException("Jedan ili više proizvoda na stavkama nije pronađen.");
        }
    }

    private void ReplaceItems(
        AcquisitionRequestEntity entity,
        IReadOnlyCollection<UpdateAcquisitionRequestCommandItem> items)
    {
        if (entity.Items.Count > 0)
        {
            ctx.AcquisitionRequestItems.RemoveRange(entity.Items);
            entity.Items.Clear();
        }

        var nowUtc = DateTime.UtcNow;
        foreach (var item in items)
        {
            entity.Items.Add(new AcquisitionRequestItemEntity
            {
                ProductId = item.ProductId,
                Title = item.Title.Trim(),
                Quantity = item.Quantity,
                EstimatedUnitCostBam = item.EstimatedUnitCostBam,
                LineEstimatedCostBam = item.Quantity * item.EstimatedUnitCostBam,
                CreatedAtUtc = nowUtc
            });
        }
    }
}
