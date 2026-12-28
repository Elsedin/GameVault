using System.Globalization;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Create;
using Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Import;

public sealed class ImportAcquisitionRequestsCommandHandler(
    IAppDbContext ctx,
    IAcquisitionRequestFileService files,
    ISender sender)
    : IRequestHandler<ImportAcquisitionRequestsCommand, ImportAcquisitionRequestsCommandDto>
{
    public async Task<ImportAcquisitionRequestsCommandDto> Handle(
        ImportAcquisitionRequestsCommand request,
        CancellationToken ct)
    {
        var format = AcquisitionRequestFileFormats.FromFileName(request.FileName)
            ?? throw new MarketBusinessRuleException("import.invalid_format", "Dozvoljeni formati su csv, xlsx i json.");

        IReadOnlyList<AcquisitionRequestImportRow> rows;
        try
        {
            rows = files.ReadImport(format, request.Content);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new MarketBusinessRuleException(
                "import.invalid_file",
                "Fajl nije moguće pročitati.",
                ex);
        }

        var suppliers = await ctx.Suppliers
            .AsNoTracking()
            .Select(s => new { s.Id, s.Name })
            .ToListAsync(ct);

        var errors = new List<ImportAcquisitionRequestRowErrorDto>();
        var importedCount = 0;

        foreach (var row in rows)
        {
            var error = ValidateRow(row, suppliers.Select(s => (s.Id, s.Name)).ToList(), out var supplierId, out var qty, out var cost);
            if (error is not null)
            {
                errors.Add(new ImportAcquisitionRequestRowErrorDto
                {
                    Row = row.RowNumber,
                    Message = error
                });
                continue;
            }

            await sender.Send(new CreateAcquisitionRequestCommand
            {
                ProposedProductName = row.ProposedProductName!.Trim(),
                SupplierId = supplierId,
                ProposedLicenseQty = qty,
                EstimatedCostBam = cost,
                Items = []
            }, ct);

            importedCount++;
        }

        return new ImportAcquisitionRequestsCommandDto
        {
            ImportedCount = importedCount,
            SkippedCount = errors.Count,
            Errors = errors
        };
    }

    private static string? ValidateRow(
        AcquisitionRequestImportRow row,
        IReadOnlyList<(int Id, string Name)> suppliers,
        out int? supplierId,
        out int qty,
        out decimal cost)
    {
        supplierId = null;
        qty = 0;
        cost = 0;

        var name = row.ProposedProductName?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Naziv igre je obavezan.";
        }

        if (name.Length > AcquisitionRequestEntity.Constraints.ProposedProductNameMaxLength)
        {
            return $"Naziv igre može imati najviše {AcquisitionRequestEntity.Constraints.ProposedProductNameMaxLength} znakova.";
        }

        if (!int.TryParse(row.ProposedLicenseQty, NumberStyles.Integer, CultureInfo.InvariantCulture, out qty) || qty <= 0)
        {
            return "Količina licenci mora biti veća od 0.";
        }

        if (!decimal.TryParse(row.EstimatedCostBam, NumberStyles.Number, CultureInfo.InvariantCulture, out cost) || cost < 0)
        {
            return "Procijenjeni trošak ne može biti negativan.";
        }

        var supplierName = row.SupplierName?.Trim();
        if (string.IsNullOrWhiteSpace(supplierName))
        {
            return null;
        }

        var matches = suppliers
            .Where(s => string.Equals(s.Name, supplierName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matches.Count == 0)
        {
            return $"Dobavljač '{supplierName}' nije pronađen.";
        }

        if (matches.Count > 1)
        {
            return $"Dobavljač '{supplierName}' nije jedinstven.";
        }

        supplierId = matches[0].Id;
        return null;
    }
}
