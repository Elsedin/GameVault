namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Report;

public sealed class AcquisitionRequestDetailReportModel
{
    public required int Id { get; init; }
    public required string RequestNumber { get; init; }
    public required string ProposedProductName { get; init; }
    public required string? Description { get; init; }
    public required string? SupplierName { get; init; }
    public required string? PublisherName { get; init; }
    public required string? DeveloperStudioName { get; init; }
    public required DateTime? ReleaseDate { get; init; }
    public required int ProposedLicenseQty { get; init; }
    public required decimal EstimatedCostBam { get; init; }
    public required AcquisitionRequestStatus Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required DateTime? SubmittedAtUtc { get; init; }
    public required DateTime GeneratedAtUtc { get; init; }
    public required IReadOnlyList<AcquisitionRequestDetailReportItemModel> Items { get; init; }
}

public sealed class AcquisitionRequestDetailReportItemModel
{
    public required string Title { get; init; }
    public required int Quantity { get; init; }
    public required decimal EstimatedUnitCostBam { get; init; }
    public required decimal LineEstimatedCostBam { get; init; }
}

public sealed class AcquisitionRequestPeriodReportModel
{
    public required DateOnly DateFrom { get; init; }
    public required DateOnly DateTo { get; init; }
    public required DateTime GeneratedAtUtc { get; init; }
    public required IReadOnlyList<AcquisitionRequestPeriodReportRowModel> Rows { get; init; }
}

public sealed class AcquisitionRequestPeriodReportRowModel
{
    public required string RequestNumber { get; init; }
    public required string ProposedProductName { get; init; }
    public required string? SupplierName { get; init; }
    public required AcquisitionRequestStatus Status { get; init; }
    public required int ProposedLicenseQty { get; init; }
    public required decimal EstimatedCostBam { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
