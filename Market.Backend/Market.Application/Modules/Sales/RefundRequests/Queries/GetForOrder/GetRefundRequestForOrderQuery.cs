namespace Market.Application.Modules.Sales.RefundRequests.Queries.GetForOrder;

public sealed class GetRefundRequestForOrderQuery : IRequest<RefundRequestDto?>
{
    public int OrderId { get; set; }
}
