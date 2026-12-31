namespace Market.Application.Modules.Sales.RefundRequests.Queries.Report;

public sealed class GetRefundRequestReportQueryHandler(
    IAppDbContext ctx,
    IRefundRequestPdfGenerator pdfGenerator,
    TimeProvider clock)
    : IRequestHandler<GetRefundRequestReportQuery, RefundRequestReportFileDto>
{
    public async Task<RefundRequestReportFileDto> Handle(
        GetRefundRequestReportQuery request,
        CancellationToken ct)
    {
        var generatedAtUtc = clock.GetUtcNow().UtcDateTime;

        if (request.Id is int id)
        {
            return await BuildDetailReportAsync(id, generatedAtUtc, ct);
        }

        return await BuildPeriodReportAsync(request.DateFrom!.Value, request.DateTo!.Value, generatedAtUtc, ct);
    }

    private async Task<RefundRequestReportFileDto> BuildDetailReportAsync(
        int id,
        DateTime generatedAtUtc,
        CancellationToken ct)
    {
        var model = await ctx.RefundRequests
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new RefundRequestDetailReportModel
            {
                Id = x.Id,
                OrderId = x.OrderId,
                OrderNumber = x.Order != null ? x.Order.OrderNumber : null,
                UserEmail = x.User != null ? x.User.Email : null,
                PaymentTransactionId = x.PaymentTransactionId,
                Reason = x.Reason,
                Status = x.Status,
                RefundCurrencyCode = x.RefundCurrencyCode,
                RefundAmount = x.RefundAmount,
                ExchangeRateUsed = x.ExchangeRateUsed,
                ProviderRefundId = x.ProviderRefundId,
                ReviewComment = x.ReviewComment,
                RequestedAtUtc = x.RequestedAtUtc,
                ReviewedAtUtc = x.ReviewedAtUtc,
                CompletedAtUtc = x.CompletedAtUtc,
                GeneratedAtUtc = generatedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (model is null)
        {
            throw new MarketNotFoundException($"Refund request (ID={id}) was not found.");
        }

        return new RefundRequestReportFileDto
        {
            Content = pdfGenerator.GenerateDetail(model),
            FileName = $"refund-request-{model.Id}.pdf"
        };
    }

    private async Task<RefundRequestReportFileDto> BuildPeriodReportAsync(
        DateOnly dateFrom,
        DateOnly dateTo,
        DateTime generatedAtUtc,
        CancellationToken ct)
    {
        var fromUtc = dateFrom.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toExclusiveUtc = dateTo.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var rows = await ctx.RefundRequests
            .AsNoTracking()
            .Where(x => x.RequestedAtUtc >= fromUtc && x.RequestedAtUtc < toExclusiveUtc)
            .OrderByDescending(x => x.RequestedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new RefundRequestPeriodReportRowModel
            {
                Id = x.Id,
                OrderNumber = x.Order != null ? x.Order.OrderNumber : null,
                UserEmail = x.User != null ? x.User.Email : null,
                Status = x.Status,
                RefundCurrencyCode = x.RefundCurrencyCode,
                RefundAmount = x.RefundAmount,
                ExchangeRateUsed = x.ExchangeRateUsed,
                RequestedAtUtc = x.RequestedAtUtc
            })
            .ToListAsync(ct);

        var model = new RefundRequestPeriodReportModel
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            GeneratedAtUtc = generatedAtUtc,
            Rows = rows
        };

        return new RefundRequestReportFileDto
        {
            Content = pdfGenerator.GeneratePeriod(model),
            FileName = $"refund-requests-{dateFrom:yyyy-MM-dd}-{dateTo:yyyy-MM-dd}.pdf"
        };
    }
}
