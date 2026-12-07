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
                IsPublished = x.IsPublished,
                Status = x.Status,
                Description = x.Description,
                PriceBam = x.PriceBam,
                CoverImagePath = x.CoverImagePath
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto == null)
        {
            throw new MarketNotFoundException($"Proizvod (ID={request.Id}) nije pronađen.");
        }

        return dto;
    }
}
