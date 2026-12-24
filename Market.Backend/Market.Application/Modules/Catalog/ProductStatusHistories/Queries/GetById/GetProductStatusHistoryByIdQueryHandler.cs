namespace Market.Application.Modules.Catalog.ProductStatusHistories.Queries.GetById;

public sealed class GetProductStatusHistoryByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetProductStatusHistoryByIdQuery, GetProductStatusHistoryByIdQueryDto>
{
    public async Task<GetProductStatusHistoryByIdQueryDto> Handle(
        GetProductStatusHistoryByIdQuery request,
        CancellationToken ct)
    {
        var dto = await ctx.ProductStatusHistories
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetProductStatusHistoryByIdQueryDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product != null ? x.Product.Name : null,
                FromStatus = x.FromStatus,
                ToStatus = x.ToStatus,
                Reason = x.Reason,
                ChangedByUserId = x.ChangedByUserId,
                ChangedByUserName = x.ChangedByUser != null
                    ? x.ChangedByUser.Firstname + " " + x.ChangedByUser.Lastname
                    : string.Empty,
                ChangedAtUtc = x.ChangedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
        {
            throw new MarketNotFoundException(
                $"Zapis historije statusa (ID={request.Id}) nije pronađen.");
        }

        return dto;
    }
}
