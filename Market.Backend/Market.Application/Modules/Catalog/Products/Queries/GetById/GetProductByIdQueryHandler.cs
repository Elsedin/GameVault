namespace Market.Application.Modules.Catalog.Products.Queries.GetById;

public class GetProductByIdQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
    : IRequestHandler<GetProductByIdQuery, GetProductByIdQueryDto>
{
    public async Task<GetProductByIdQueryDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var q = context.Products
            .Where(c => c.Id == request.Id);

        if (!currentUser.IsAdmin)
        {
            q = q.Where(x => x.IsPublished);
        }

        var dto = await q
            .Select(x => new GetProductByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ReleaseDate = x.ReleaseDate,
                PublisherId = x.PublisherId,
                PublisherName = x.Publisher != null ? x.Publisher.Name : null,
                DeveloperStudioId = x.DeveloperStudioId,
                DeveloperStudioName = x.DeveloperStudio != null ? x.DeveloperStudio.Name : null,
                PriceBam = x.PriceBam,
                Status = x.Status,
                AvailableLicenseCount = x.AvailableLicenseCount,
                IsPublished = x.IsPublished,
                CoverImagePath = x.CoverImagePath,
                GenreIds = x.ProductGenres.Select(pg => pg.GenreId).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto == null)
        {
            throw new MarketNotFoundException($"Proizvod (ID={request.Id}) nije pronađen.");
        }

        return dto;
    }
}
