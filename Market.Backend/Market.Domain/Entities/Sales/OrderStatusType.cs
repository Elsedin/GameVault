namespace Market.Domain.Entities.Sales;

/// <summary>
/// States of a digital purchase.
/// </summary>
public enum OrderStatusType
{
    Draft = 1,

    PendingPayment = 2,

    Paid = 3,

    Refunded = 4,

    Cancelled = 5
}
