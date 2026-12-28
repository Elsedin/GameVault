namespace Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

public sealed class AcquisitionRequestImportRow
{
    public required int RowNumber { get; init; }

    public string? ProposedProductName { get; init; }

    public string? SupplierName { get; init; }

    public string? ProposedLicenseQty { get; init; }

    public string? EstimatedCostBam { get; init; }
}
