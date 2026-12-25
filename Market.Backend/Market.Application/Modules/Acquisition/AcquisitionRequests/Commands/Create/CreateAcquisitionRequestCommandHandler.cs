using System.Globalization;
using Market.Application.Modules.Notifications;

namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Create;

public sealed class CreateAcquisitionRequestCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateAcquisitionRequestCommand, int>
{
    public async Task<int> Handle(CreateAcquisitionRequestCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        await ValidateLookupsAsync(request, ct);

        var nowUtc = DateTime.UtcNow;
        var entity = new AcquisitionRequestEntity
        {
            RequestNumber = await GenerateUniqueRequestNumberAsync(nowUtc, ct),
            CreatedByUserId = userId,
            SupplierId = request.SupplierId,
            ProposedProductName = request.ProposedProductName.Trim(),
            Description = request.Description?.Trim(),
            ReleaseDate = request.ReleaseDate,
            PublisherId = request.PublisherId,
            DeveloperStudioId = request.DeveloperStudioId,
            ProposedLicenseQty = request.ProposedLicenseQty,
            EstimatedCostBam = request.EstimatedCostBam,
            Status = AcquisitionRequestStatus.Draft,
            CreatedAtUtc = nowUtc
        };

        foreach (var item in request.Items)
        {
            var quantity = item.Quantity;
            var unitCost = item.EstimatedUnitCostBam;
            entity.Items.Add(new AcquisitionRequestItemEntity
            {
                ProductId = item.ProductId,
                Title = item.Title.Trim(),
                Quantity = quantity,
                EstimatedUnitCostBam = unitCost,
                LineEstimatedCostBam = quantity * unitCost,
                CreatedAtUtc = nowUtc
            });
        }

        ctx.AcquisitionRequests.Add(entity);
        await ctx.SaveChangesAsync(ct);

        await NotificationWriter.NotifyAdminsAsync(
            ctx,
            NotificationType.AcquisitionSubmitted,
            "Novi zahtjev za nabavku",
            $"Zahtjev {entity.RequestNumber} ({entity.ProposedProductName}) je kreiran.",
            "AcquisitionRequest",
            entity.Id,
            ct);
        await ctx.SaveChangesAsync(ct);

        return entity.Id;
    }

    private async Task ValidateLookupsAsync(CreateAcquisitionRequestCommand request, CancellationToken ct)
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

    private async Task<string> GenerateUniqueRequestNumberAsync(DateTime nowUtc, CancellationToken ct)
    {
        for (var attempt = 0; attempt < 8; attempt++)
        {
            var random = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
            var number = string.Create(CultureInfo.InvariantCulture, $"AR-{nowUtc:yyyyMMdd}-{random}");

            if (!await ctx.AcquisitionRequests.AnyAsync(x => x.RequestNumber == number, ct))
            {
                return number;
            }
        }

        throw new MarketConflictException("Nije moguće generisati jedinstveni broj zahtjeva.");
    }
}
