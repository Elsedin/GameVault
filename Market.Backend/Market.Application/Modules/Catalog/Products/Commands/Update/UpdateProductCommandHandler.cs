using Market.Application.Modules.Catalog.ProductStatusHistories;

namespace Market.Application.Modules.Catalog.Products.Commands.Update;

public sealed class UpdateProductCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
            : IRequestHandler<UpdateProductCommand, Unit>
{
    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var entity = await ctx.Products
            .Where(x => x.Id == request.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new MarketNotFoundException($"Proizvod (ID={request.Id}) nije pronađen.");

        var name = request.Name.Trim();
        var normalized = name.ToLower();
        if (await ctx.Products.AnyAsync(p => p.Id != request.Id && p.Name.ToLower() == normalized, ct))
            throw new MarketConflictException("Proizvod sa ovim nazivom već postoji.");

        await ValidateLookupsAsync(request.PublisherId, request.DeveloperStudioId, request.GenreIds, ct);

        var previousStatus = entity.Status;

        entity.Name = name;
        entity.Description = request.Description?.Trim();
        entity.ReleaseDate = request.ReleaseDate;
        entity.PublisherId = request.PublisherId;
        entity.DeveloperStudioId = request.DeveloperStudioId;
        entity.PriceBam = request.PriceBam;
        entity.AvailableLicenseCount = request.AvailableLicenseCount;
        entity.IsPublished = request.IsPublished;

        if (request.Status.HasValue)
        {
            entity.Status = request.Status.Value;
        }
        else
        {
            if (request.IsPublished && entity.Status == ProductStatus.Draft)
                entity.Status = ProductStatus.Published;
            if (!request.IsPublished && entity.Status == ProductStatus.Published)
                entity.Status = ProductStatus.Suspended;
        }

        if (entity.Status != previousStatus)
        {
            ctx.ProductStatusHistories.Add(ProductStatusHistoryWriter.Create(
                entity.Id,
                previousStatus,
                entity.Status,
                request.StatusChangeReason,
                userId,
                DateTime.UtcNow));
        }

        await ReplaceGenresAsync(entity.Id, request.GenreIds, ct);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }

    private async Task ValidateLookupsAsync(
        int? publisherId,
        int? studioId,
        IReadOnlyCollection<int> genreIds,
        CancellationToken ct)
    {
        if (publisherId is int pid &&
            !await ctx.Publishers.AnyAsync(p => p.Id == pid, ct))
        {
            throw new MarketNotFoundException($"Izdavač (ID={pid}) nije pronađen.");
        }

        if (studioId is int sid &&
            !await ctx.DeveloperStudios.AnyAsync(s => s.Id == sid, ct))
        {
            throw new MarketNotFoundException($"Studio (ID={sid}) nije pronađen.");
        }

        var distinctGenreIds = genreIds.Distinct().ToList();
        if (distinctGenreIds.Count == 0)
        {
            return;
        }

        var existingCount = await ctx.Genres.CountAsync(g => distinctGenreIds.Contains(g.Id), ct);
        if (existingCount != distinctGenreIds.Count)
        {
            throw new MarketNotFoundException("Jedan ili više žanrova nije pronađen.");
        }
    }

    private async Task ReplaceGenresAsync(int productId, IEnumerable<int> genreIds, CancellationToken ct)
    {
        var existing = await ctx.ProductGenres
            .Where(pg => pg.ProductId == productId)
            .ToListAsync(ct);

        if (existing.Count > 0)
        {
            ctx.ProductGenres.RemoveRange(existing);
        }

        foreach (var genreId in genreIds.Distinct())
        {
            ctx.ProductGenres.Add(new ProductGenreEntity
            {
                ProductId = productId,
                GenreId = genreId
            });
        }
    }
}
