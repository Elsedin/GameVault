namespace Market.Application.Modules.Sales.Orders.Queries.GetById;

public sealed class GetOrderByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
        : IRequestHandler<GetOrderByIdQuery, GetOrderByIdQueryDto>
{

    public async Task<GetOrderByIdQueryDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var q = ctx.Orders
            .Where(c => c.Id == request.Id);

        if (!currentUser.IsAdmin)
        {
            q = q.Where(x => x.UserId == currentUser.UserId);
        }

        var dto = await q
            .Select(x => new GetOrderByIdQueryDto
            {
                Id = x.Id,
                ReferenceNumber = x.OrderNumber,
                User = new GetByIdOrderQueryDtoUser
                {
                    UserFirstname = x.User!.Firstname,
                    UserLastname = x.User!.Lastname,
                    UserAddress = x.User!.Address,
                    UserCity = x.User!.City,
                },
                OrderedAtUtc = x.OrderedAtUtc,
                PaidAtUtc = x.PaidAtUtc,
                Status = x.Status,
                TotalAmount = x.TotalAmount,
                CurrencyCode = x.CurrencyCode,
                ExchangeRateUsed = x.ExchangeRateUsed,
                TotalAmountBam = x.TotalAmountBam,
                Note = x.Note,
                //"x.Items" ili "ctx.OrderItems.Where(x => x.OrderId == x.Id)"
                Items = x.Items.Select(i => new GetByIdOrderQueryDtoItem
                {
                    Id = i.Id,
                    Product = new GetByIdOrderQueryDtoItemProduct
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        ProductCategoryName = string.Empty
                    },
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList()
            }).FirstOrDefaultAsync(ct);

        if (dto == null)
        {
            throw new MarketNotFoundException($"Narudžba (ID={request.Id}) nije pronađena.");
        }

        return dto;
    }
}
