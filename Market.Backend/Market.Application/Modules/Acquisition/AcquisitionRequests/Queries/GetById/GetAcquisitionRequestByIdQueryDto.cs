namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;

public sealed class GetAcquisitionRequestByIdQueryDto
{
    public required int Id { get; init; }
    public required string RequestNumber { get; init; }
    public required int CreatedByUserId { get; init; }
    public required string CreatedByUserName { get; init; }
    public required int? SupplierId { get; init; }
    public required string? SupplierName { get; init; }
    public required string ProposedProductName { get; init; }
    public required string? Description { get; init; }
    public required DateTime? ReleaseDate { get; init; }
    public required int? PublisherId { get; init; }
    public required string? PublisherName { get; init; }
    public required int? DeveloperStudioId { get; init; }
    public required string? DeveloperStudioName { get; init; }
    public required int ProposedLicenseQty { get; init; }
    public required decimal EstimatedCostBam { get; init; }
    public required AcquisitionRequestStatus Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required DateTime? SubmittedAtUtc { get; init; }
    public required int? DecisionByUserId { get; init; }
    public required string? DecisionByUserName { get; init; }
    public required DateTime? DecisionAtUtc { get; init; }
    public required string? DecisionComment { get; init; }
    public required IReadOnlyList<GetAcquisitionRequestByIdQueryDtoItem> Items { get; init; }
}

public sealed class GetAcquisitionRequestByIdQueryDtoItem
{
    public required int Id { get; init; }
    public required int? ProductId { get; init; }
    public required string Title { get; init; }
    public required int Quantity { get; init; }
    public required decimal EstimatedUnitCostBam { get; init; }
    public required decimal LineEstimatedCostBam { get; init; }
}
