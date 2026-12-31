namespace Market.Application.Modules.Sales.RefundRequests.Commands.Create;

public sealed class CreateRefundRequestCommand : IRequest<int>
{
    public int OrderId { get; set; }

    public string Reason { get; set; } = string.Empty;
}
