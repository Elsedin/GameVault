namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.Report;

public sealed class GetPaymentTransactionReportQueryHandler(
    IAppDbContext ctx,
    IPaymentTransactionPdfGenerator pdfGenerator,
    TimeProvider clock)
    : IRequestHandler<GetPaymentTransactionReportQuery, PaymentTransactionReportFileDto>
{
    public async Task<PaymentTransactionReportFileDto> Handle(
        GetPaymentTransactionReportQuery request,
        CancellationToken ct)
    {
        var generatedAtUtc = clock.GetUtcNow().UtcDateTime;

        if (request.Id is int id)
        {
            return await BuildDetailReportAsync(id, generatedAtUtc, ct);
        }

        return await BuildPeriodReportAsync(request.DateFrom!.Value, request.DateTo!.Value, generatedAtUtc, ct);
    }

    private async Task<PaymentTransactionReportFileDto> BuildDetailReportAsync(
        int id,
        DateTime generatedAtUtc,
        CancellationToken ct)
    {
        var model = await ctx.PaymentTransactions
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new PaymentTransactionDetailReportModel
            {
                Id = x.Id,
                OrderId = x.OrderId,
                OrderNumber = x.Order != null ? x.Order.OrderNumber : null,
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
                CompletedAtUtc = x.CompletedAtUtc,
                GeneratedAtUtc = generatedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (model is null)
        {
            throw new MarketNotFoundException($"Payment transaction (ID={id}) was not found.");
        }

        return new PaymentTransactionReportFileDto
        {
            Content = pdfGenerator.GenerateDetail(model),
            FileName = $"payment-transaction-{model.Id}.pdf"
        };
    }

    private async Task<PaymentTransactionReportFileDto> BuildPeriodReportAsync(
        DateOnly dateFrom,
        DateOnly dateTo,
        DateTime generatedAtUtc,
        CancellationToken ct)
    {
        var fromUtc = dateFrom.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toExclusiveUtc = dateTo.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var rows = await ctx.PaymentTransactions
            .AsNoTracking()
            .Where(x => x.CreatedAtUtc >= fromUtc && x.CreatedAtUtc < toExclusiveUtc)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new PaymentTransactionPeriodReportRowModel
            {
                Id = x.Id,
                OrderNumber = x.Order != null ? x.Order.OrderNumber : null,
                UserEmail = x.User != null ? x.User.Email : null,
                Status = x.Status,
                CurrencyCode = x.CurrencyCode,
                Amount = x.Amount,
                ExchangeRateUsed = x.ExchangeRateUsed,
                AmountBam = x.AmountBam,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);

        var model = new PaymentTransactionPeriodReportModel
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            GeneratedAtUtc = generatedAtUtc,
            Rows = rows
        };

        return new PaymentTransactionReportFileDto
        {
            Content = pdfGenerator.GeneratePeriod(model),
            FileName = $"payment-transactions-{dateFrom:yyyy-MM-dd}-{dateTo:yyyy-MM-dd}.pdf"
        };
    }
}
