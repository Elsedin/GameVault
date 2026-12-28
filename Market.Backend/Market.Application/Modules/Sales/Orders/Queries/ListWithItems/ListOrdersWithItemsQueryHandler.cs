namespace Market.Application.Modules.Sales.Orders.Queries.ListWithItems;

public sealed class ListOrdersWithItemsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
        : IRequestHandler<ListOrdersWithItemsQuery, PageResult<ListOrdersWithItemsQueryDto>>
{

    public async Task<PageResult<ListOrdersWithItemsQueryDto>> Handle(ListOrdersWithItemsQuery request, CancellationToken ct)
    {
        var q = ctx.Orders.AsNoTracking();

        if (!currentUser.IsAdmin)
        {
            q = q.Where(x => x.UserId == currentUser.UserId);
        }
        var searchTerm = request.Search?.Trim().ToLower() ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            q = q.Where(x => x.OrderNumber.ToLower().Contains(searchTerm));
        }

        // Newest orders first; ThenByDescending(Id) makes the order stable (OrderedAtUtc is not unique),
        // so paging never skips or repeats rows.
        var projectedQuery = q.OrderByDescending(x => x.OrderedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListOrdersWithItemsQueryDto
            {
                Id = x.Id,
                ReferenceNumber = x.OrderNumber,
                User = new ListOrdersWithItemsQueryDtoUser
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
                TotalAmountBam = x.TotalAmountBam,
                Note = x.Note,
                //"x.Items" ili "ctx.OrderItems.Where(x => x.OrderId == x.Id)"
                Items = x.Items.Select(i => new ListOrdersWithItemsQueryDtoItem
                {
                    Id = i.Id,
                    Product = new ListOrdersWithItemsQueryDtoItemProduct
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        ProductCategoryName = ""
                    },
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList()
            });

        return await PageResult<ListOrdersWithItemsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
