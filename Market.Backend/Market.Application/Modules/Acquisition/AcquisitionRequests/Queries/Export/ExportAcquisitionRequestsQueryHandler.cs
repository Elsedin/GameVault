using Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Export;

public sealed class ExportAcquisitionRequestsQueryHandler(
    IAppDbContext ctx,
    IAcquisitionRequestFileService files)
    : IRequestHandler<ExportAcquisitionRequestsQuery, AcquisitionRequestExportFileDto>
{
    public async Task<AcquisitionRequestExportFileDto> Handle(
        ExportAcquisitionRequestsQuery request,
        CancellationToken ct)
    {
        var format = AcquisitionRequestFileFormats.Normalize(request.Format);
        var q = ctx.AcquisitionRequests.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim().ToLower();
            q = q.Where(x =>
                x.RequestNumber.ToLower().Contains(searchTerm) ||
                x.ProposedProductName.ToLower().Contains(searchTerm));
        }

        if (request.Status is not null)
        {
            q = q.Where(x => x.Status == request.Status);
        }

        var rows = await q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new AcquisitionRequestExportRow
            {
                RequestNumber = x.RequestNumber,
                ProposedProductName = x.ProposedProductName,
                SupplierName = x.Supplier != null ? x.Supplier.Name : null,
                ProposedLicenseQty = x.ProposedLicenseQty,
                EstimatedCostBam = x.EstimatedCostBam,
                Status = x.Status.ToString(),
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);

        return new AcquisitionRequestExportFileDto
        {
            Content = files.WriteExport(format, rows),
            FileName = $"acquisition-requests.{format}",
            ContentType = AcquisitionRequestFileFormats.ContentType(format)
        };
    }
}
