namespace Market.Application.Modules.Sales.RefundRequests.Commands.Reject;

public sealed class RejectRefundRequestCommand : IRequest
{
    public int Id { get; set; }

    public string? ReviewComment { get; set; }
}
