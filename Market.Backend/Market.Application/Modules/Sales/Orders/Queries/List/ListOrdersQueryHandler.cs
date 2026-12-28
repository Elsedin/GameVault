namespace Market.Application.Modules.Sales.Orders.Queries.List;

public sealed class ListOrdersQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
        : IRequestHandler<ListOrdersQuery, PageResult<ListOrdersQueryDto>>
{

    public async Task<PageResult<ListOrdersQueryDto>> Handle(ListOrdersQuery request, CancellationToken ct)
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

        if (request.Status is not null)
        {
            q = q.Where(x => x.Status == request.Status);
        }

        var projectedQuery = q.Select(x => new ListOrdersQueryDto
        {
            Id = x.Id,
            ReferenceNumber = x.OrderNumber,
            User = new ListOrdersQueryDtoUser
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
        });

        projectedQuery = ApplySort(projectedQuery, request);

        return await PageResult<ListOrdersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }

    private static IQueryable<ListOrdersQueryDto> ApplySort(
        IQueryable<ListOrdersQueryDto> query,
        ListOrdersQuery request)
    {
        if (string.IsNullOrWhiteSpace(request.SortBy))
        {
            // Newest first; ThenByDescending(Id) keeps paging stable.
            return query
                .OrderByDescending(x => x.OrderedAtUtc)
                .ThenByDescending(x => x.Id);
        }

        var sortBy = request.SortBy.Trim();
        var desc = request.SortDesc;

        IOrderedQueryable<ListOrdersQueryDto> ordered = sortBy.ToLowerInvariant() switch
        {
            "referencenumber" => desc
                ? query.OrderByDescending(x => x.ReferenceNumber)
                : query.OrderBy(x => x.ReferenceNumber),
            "customer" => desc
                ? query.OrderByDescending(x => x.User.UserLastname).ThenByDescending(x => x.User.UserFirstname)
                : query.OrderBy(x => x.User.UserLastname).ThenBy(x => x.User.UserFirstname),
            "orderedat" => desc
                ? query.OrderByDescending(x => x.OrderedAtUtc)
                : query.OrderBy(x => x.OrderedAtUtc),
            // BAM total, so BAM and EUR orders are compared by the same amount
            "totalamount" => desc
                ? query.OrderByDescending(x => x.TotalAmountBam)
                : query.OrderBy(x => x.TotalAmountBam),
            "status" => desc
                ? query.OrderByDescending(x => x.Status)
                : query.OrderBy(x => x.Status),
            _ => query.OrderByDescending(x => x.OrderedAtUtc)
        };

        return desc
            ? ordered.ThenByDescending(x => x.Id)
            : ordered.ThenBy(x => x.Id);
    }
}
