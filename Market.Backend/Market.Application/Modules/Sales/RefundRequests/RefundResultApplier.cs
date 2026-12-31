using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests;

/// <summary>Marks a confirmed Stripe refund on the request and the paid order.</summary>
public static class RefundResultApplier
{
    public static void ApplyCompleted(RefundRequestEntity request, OrderEntity order, DateTime nowUtc)
    {
        if (request.Status == RefundRequestStatus.Completed && order.Status == OrderStatusType.Refunded)
            return;

        request.Status = RefundRequestStatus.Completed;
        request.CompletedAtUtc = nowUtc;

        if (order.Status == OrderStatusType.Paid)
            order.Status = OrderStatusType.Refunded;
    }
}
