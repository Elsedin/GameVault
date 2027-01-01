namespace Market.Application.Modules.Dashboard.Queries.GetCatalogStats;

public sealed class GetCatalogDashboardStatsQueryDto
{
    public required IReadOnlyList<AcquisitionRequestStatusCountDto> AcquisitionRequestsByStatus { get; init; }

    public required IReadOnlyList<ProductStatusCountDto> ProductsByStatus { get; init; }
}

public sealed class AcquisitionRequestStatusCountDto
{
    public required AcquisitionRequestStatus Status { get; init; }

    public required int Count { get; init; }
}

public sealed class ProductStatusCountDto
{
    public required ProductStatus Status { get; init; }

    public required int Count { get; init; }
}
