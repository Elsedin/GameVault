namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;

public sealed class ListAcquisitionRequestsQuery : BasePagedQuery<ListAcquisitionRequestsQueryDto>
{
    /// <summary>Search by request number or proposed product name (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only requests in this status. (optional)</summary>
    public AcquisitionRequestStatus? Status { get; init; }
}
