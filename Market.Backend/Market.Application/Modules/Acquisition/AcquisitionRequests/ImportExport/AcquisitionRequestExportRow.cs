namespace Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

public sealed class AcquisitionRequestExportRow
{
    public required string RequestNumber { get; init; }

    public required string ProposedProductName { get; init; }

    public required string? SupplierName { get; init; }

    public required int ProposedLicenseQty { get; init; }

    public required decimal EstimatedCostBam { get; init; }

    public required string Status { get; init; }

    public required DateTime CreatedAtUtc { get; init; }
}
