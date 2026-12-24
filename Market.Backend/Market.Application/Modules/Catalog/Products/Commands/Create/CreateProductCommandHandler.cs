using Market.Application.Modules.Catalog.ProductStatusHistories;

namespace Market.Application.Modules.Catalog.Products.Commands.Create;

public class CreateProductCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        var name = request.Name.Trim();
        var normalized = name.ToLower();
        if (await ctx.Products.AnyAsync(p => p.Name.ToLower() == normalized, ct))
        {
            throw new MarketConflictException("Proizvod sa ovim nazivom već postoji.");
        }

        await ValidateLookupsAsync(request.PublisherId, request.DeveloperStudioId, request.GenreIds, ct);

        var status = request.Status
            ?? (request.IsPublished ? ProductStatus.Published : ProductStatus.Draft);

        var product = new ProductEntity
        {
            Name = name,
            Description = request.Description?.Trim(),
            ReleaseDate = request.ReleaseDate,
            PublisherId = request.PublisherId,
            DeveloperStudioId = request.DeveloperStudioId,
            PriceBam = request.PriceBam,
            Status = status,
            AvailableLicenseCount = request.AvailableLicenseCount,
            IsPublished = request.IsPublished
        };

        ctx.Products.Add(product);
        await ctx.SaveChangesAsync(ct);

        // Initial status is stored as From = To because there is no previous status.
        ctx.ProductStatusHistories.Add(ProductStatusHistoryWriter.Create(
            product.Id,
            status,
            status,
            request.StatusChangeReason,
            userId,
            DateTime.UtcNow));

        await ReplaceGenresAsync(product.Id, request.GenreIds, ct);
        await ctx.SaveChangesAsync(ct);

        return product.Id;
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
