namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;

public sealed class ListAcquisitionRequestsQuery : BasePagedQuery<ListAcquisitionRequestsQueryDto>
{
    /// <summary>Search by request number or proposed product name (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only requests in this status. (optional)</summary>
    public AcquisitionRequestStatus? Status { get; init; }

    /// <summary>
    /// Column to sort by: requestNumber, proposedProductName, supplierName,
    /// proposedLicenseQty, estimatedCostBam, status, createdAtUtc. (optional)
    /// Empty keeps the default newest-first order.
    /// </summary>
    public string? SortBy { get; init; }

    /// <summary>True sorts descending. Used only when SortBy is set.</summary>
    public bool SortDesc { get; init; }
}
