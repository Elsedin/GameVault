namespace Market.Application.Modules.Catalog.ProductStatusHistories.Queries.List;

public sealed class ListProductStatusHistoriesQueryDto
{
    public required int Id { get; init; }
    public required int ProductId { get; init; }
    public required string? ProductName { get; init; }
    public required ProductStatus FromStatus { get; init; }
    public required ProductStatus ToStatus { get; init; }
    public required string Reason { get; init; }
    public required int ChangedByUserId { get; init; }
    public required string ChangedByUserName { get; init; }
    public required DateTime ChangedAtUtc { get; init; }
}
