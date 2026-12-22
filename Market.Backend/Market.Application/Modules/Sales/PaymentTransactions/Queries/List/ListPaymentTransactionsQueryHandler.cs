namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.List;

public sealed class ListPaymentTransactionsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListPaymentTransactionsQuery, PageResult<ListPaymentTransactionsQueryDto>>
{
    public async Task<PageResult<ListPaymentTransactionsQueryDto>> Handle(
        ListPaymentTransactionsQuery request,
        CancellationToken ct)
    {
        var q = ctx.PaymentTransactions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim().ToLower();
            q = q.Where(x =>
                (x.Order != null && x.Order.OrderNumber.ToLower().Contains(searchTerm)) ||
                (x.ProviderPaymentId != null && x.ProviderPaymentId.ToLower().Contains(searchTerm)));
        }

        if (request.Status is not null)
            q = q.Where(x => x.Status == request.Status);

        if (request.OrderId is not null)
            q = q.Where(x => x.OrderId == request.OrderId);

        if (request.UserId is not null)
            q = q.Where(x => x.UserId == request.UserId);

        if (!string.IsNullOrWhiteSpace(request.CurrencyCode))
        {
            var currency = PaymentTransactionRules.NormalizeCurrency(request.CurrencyCode);
            q = q.Where(x => x.CurrencyCode == currency);
        }

        if (request.CreatedFromUtc is not null)
            q = q.Where(x => x.CreatedAtUtc >= request.CreatedFromUtc);

        if (request.CreatedToUtc is not null)
            q = q.Where(x => x.CreatedAtUtc <= request.CreatedToUtc);

        var projectedQuery = q
            .Select(x => new ListPaymentTransactionsQueryDto
            {
                Id = x.Id,
                OrderId = x.OrderId,
                OrderNumber = x.Order != null ? x.Order.OrderNumber : null,
                UserId = x.UserId,
                UserEmail = x.User != null ? x.User.Email : null,
                Provider = x.Provider,
                ProviderPaymentId = x.ProviderPaymentId,
                Status = x.Status,
                CurrencyCode = x.CurrencyCode,
                Amount = x.Amount,
                ExchangeRateUsed = x.ExchangeRateUsed,
                AmountBam = x.AmountBam,
                FailureReason = x.FailureReason,
                CreatedAtUtc = x.CreatedAtUtc,
                CompletedAtUtc = x.CompletedAtUtc
            });

        projectedQuery = ApplySort(projectedQuery, request);

        return await PageResult<ListPaymentTransactionsQueryDto>.FromQueryableAsync(
            projectedQuery, request.Paging, ct);
    }

    private static IQueryable<ListPaymentTransactionsQueryDto> ApplySort(
        IQueryable<ListPaymentTransactionsQueryDto> query,
        ListPaymentTransactionsQuery request)
    {
        if (string.IsNullOrWhiteSpace(request.SortBy))
        {
            // Newest first; ThenByDescending(Id) keeps paging stable.
            return query
                .OrderByDescending(x => x.CreatedAtUtc)
                .ThenByDescending(x => x.Id);
        }

        var sortBy = request.SortBy.Trim();
        var desc = request.SortDesc;

        IOrderedQueryable<ListPaymentTransactionsQueryDto> ordered = sortBy.ToLowerInvariant() switch
        {
            "ordernumber" => desc
                ? query.OrderByDescending(x => x.OrderNumber)
                : query.OrderBy(x => x.OrderNumber),
            "useremail" => desc
                ? query.OrderByDescending(x => x.UserEmail)
                : query.OrderBy(x => x.UserEmail),
            "status" => desc
                ? query.OrderByDescending(x => x.Status)
                : query.OrderBy(x => x.Status),
            "amount" => desc
                ? query.OrderByDescending(x => x.Amount)
                : query.OrderBy(x => x.Amount),
            "exchangerateused" => desc
                ? query.OrderByDescending(x => x.ExchangeRateUsed)
                : query.OrderBy(x => x.ExchangeRateUsed),
            "amountbam" => desc
                ? query.OrderByDescending(x => x.AmountBam)
                : query.OrderBy(x => x.AmountBam),
            "createdatutc" => desc
                ? query.OrderByDescending(x => x.CreatedAtUtc)
                : query.OrderBy(x => x.CreatedAtUtc),
            _ => query.OrderByDescending(x => x.CreatedAtUtc)
        };

        return desc
            ? ordered.ThenByDescending(x => x.Id)
            : ordered.ThenBy(x => x.Id);
    }
}
