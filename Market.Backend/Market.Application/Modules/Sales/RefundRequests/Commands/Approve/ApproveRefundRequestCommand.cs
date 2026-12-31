using Market.Application.Modules.Sales.RefundRequests.Queries;

namespace Market.Application.Modules.Sales.RefundRequests.Commands.Approve;

public sealed class ApproveRefundRequestCommand : IRequest<RefundRequestDto>
{
    public int Id { get; set; }

    public string? ReviewComment { get; set; }
}
