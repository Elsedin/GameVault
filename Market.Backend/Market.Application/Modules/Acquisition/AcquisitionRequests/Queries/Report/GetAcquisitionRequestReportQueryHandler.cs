namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Report;

public sealed class GetAcquisitionRequestReportQueryHandler(
    IAppDbContext ctx,
    IAcquisitionRequestPdfGenerator pdfGenerator,
    TimeProvider clock)
    : IRequestHandler<GetAcquisitionRequestReportQuery, AcquisitionRequestReportFileDto>
{
    public async Task<AcquisitionRequestReportFileDto> Handle(
        GetAcquisitionRequestReportQuery request,
        CancellationToken ct)
    {
        var generatedAtUtc = clock.GetUtcNow().UtcDateTime;

        if (request.Id is int id)
        {
            return await BuildDetailReportAsync(id, generatedAtUtc, ct);
        }

        return await BuildPeriodReportAsync(request.DateFrom!.Value, request.DateTo!.Value, generatedAtUtc, ct);
    }

    private async Task<AcquisitionRequestReportFileDto> BuildDetailReportAsync(
        int id,
        DateTime generatedAtUtc,
        CancellationToken ct)
    {
        var model = await ctx.AcquisitionRequests
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new AcquisitionRequestDetailReportModel
            {
                Id = x.Id,
                RequestNumber = x.RequestNumber,
                ProposedProductName = x.ProposedProductName,
                Description = x.Description,
                SupplierName = x.Supplier != null ? x.Supplier.Name : null,
                PublisherName = x.Publisher != null ? x.Publisher.Name : null,
                DeveloperStudioName = x.DeveloperStudio != null ? x.DeveloperStudio.Name : null,
                ReleaseDate = x.ReleaseDate,
                ProposedLicenseQty = x.ProposedLicenseQty,
                EstimatedCostBam = x.EstimatedCostBam,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc,
                SubmittedAtUtc = x.SubmittedAtUtc,
                GeneratedAtUtc = generatedAtUtc,
                Items = x.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new AcquisitionRequestDetailReportItemModel
                    {
                        Title = i.Title,
                        Quantity = i.Quantity,
                        EstimatedUnitCostBam = i.EstimatedUnitCostBam,
                        LineEstimatedCostBam = i.LineEstimatedCostBam
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (model is null)
        {
            throw new MarketNotFoundException($"Zahtjev za nabavku (ID={id}) nije pronađen.");
        }

        return new AcquisitionRequestReportFileDto
        {
            Content = pdfGenerator.GenerateDetail(model),
            FileName = $"acquisition-request-{model.RequestNumber}.pdf"
        };
    }

    private async Task<AcquisitionRequestReportFileDto> BuildPeriodReportAsync(
        DateOnly dateFrom,
        DateOnly dateTo,
        DateTime generatedAtUtc,
        CancellationToken ct)
    {
        var fromUtc = dateFrom.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toExclusiveUtc = dateTo.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var rows = await ctx.AcquisitionRequests
            .AsNoTracking()
            .Where(x => x.CreatedAtUtc >= fromUtc && x.CreatedAtUtc < toExclusiveUtc)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new AcquisitionRequestPeriodReportRowModel
            {
                RequestNumber = x.RequestNumber,
                ProposedProductName = x.ProposedProductName,
                SupplierName = x.Supplier != null ? x.Supplier.Name : null,
                Status = x.Status,
                ProposedLicenseQty = x.ProposedLicenseQty,
                EstimatedCostBam = x.EstimatedCostBam,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);

        var model = new AcquisitionRequestPeriodReportModel
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            GeneratedAtUtc = generatedAtUtc,
            Rows = rows
        };

        return new AcquisitionRequestReportFileDto
        {
            Content = pdfGenerator.GeneratePeriod(model),
            FileName = $"acquisition-requests-{dateFrom:yyyy-MM-dd}-{dateTo:yyyy-MM-dd}.pdf"
        };
    }
}
