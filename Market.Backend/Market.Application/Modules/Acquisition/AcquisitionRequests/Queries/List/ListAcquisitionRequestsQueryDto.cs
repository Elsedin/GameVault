namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;

public sealed class ListAcquisitionRequestsQueryDto
{
    public required int Id { get; init; }
    public required string RequestNumber { get; init; }
    public required string ProposedProductName { get; init; }
    public required int? SupplierId { get; init; }
    public required string? SupplierName { get; init; }
    public required int ProposedLicenseQty { get; init; }
    public required decimal EstimatedCostBam { get; init; }
    public required AcquisitionRequestStatus Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required DateTime? SubmittedAtUtc { get; init; }
}
