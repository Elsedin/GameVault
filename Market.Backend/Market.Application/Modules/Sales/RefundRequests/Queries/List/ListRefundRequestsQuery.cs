using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Queries.List;

public sealed class ListRefundRequestsQuery : BasePagedQuery<RefundRequestDto>
{
    public string? Search { get; init; }

    public RefundRequestStatus? Status { get; init; }

    public string? SortBy { get; init; }

    public bool SortDesc { get; init; }
}
