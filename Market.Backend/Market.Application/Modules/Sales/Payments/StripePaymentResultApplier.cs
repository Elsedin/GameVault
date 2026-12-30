using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Payments;

/// <summary>Writes a Stripe payment result onto the local transaction and order.</summary>
public static class StripePaymentResultApplier
{
    public static void ApplySucceeded(PaymentTransactionEntity transaction, OrderEntity order, DateTime nowUtc)
    {
        transaction.Status = PaymentTransactionStatus.Succeeded;
        transaction.CompletedAtUtc = nowUtc;
        transaction.FailureReason = null;

        if (order.Status == OrderStatusType.Draft)
            order.Status = OrderStatusType.PendingPayment;

        if (order.Status == OrderStatusType.PendingPayment)
        {
            order.Status = OrderStatusType.Paid;
            order.PaidAtUtc = nowUtc;
        }
    }

    public static void ApplyFailed(
        PaymentTransactionEntity transaction,
        string failureReason,
        DateTime nowUtc,
        bool canceled = false)
    {
        if (transaction.Status == PaymentTransactionStatus.Succeeded)
            return;

        transaction.Status = canceled
            ? PaymentTransactionStatus.Cancelled
            : PaymentTransactionStatus.Failed;
        transaction.CompletedAtUtc = nowUtc;
        transaction.FailureReason = Truncate(failureReason);
    }

    public static string Truncate(string value)
    {
        const int max = PaymentTransactionEntity.Constraints.FailureReasonMaxLength;
        return value.Length <= max ? value : value[..max];
    }
}
