using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Payments;

public static class StripePaymentRules
{
    public const string Provider = "Stripe";

    public const string StatusSucceeded = "succeeded";
    public const string StatusCanceled = "canceled";
    public const string StatusRequiresPaymentMethod = "requires_payment_method";

    public const string EventPaymentIntentSucceeded = "payment_intent.succeeded";
    public const string EventPaymentIntentFailed = "payment_intent.payment_failed";
    public const string EventRefundCreated = "refund.created";
    public const string EventRefundUpdated = "refund.updated";
    public const string EventRefundFailed = "refund.failed";

    public const string RefundStatusSucceeded = "succeeded";
    public const string RefundStatusPending = "pending";
    public const string RefundStatusFailed = "failed";
    public const string RefundStatusCanceled = "canceled";

    /// <summary>BAM and EUR are two-decimal currencies, so Stripe expects the amount in minor units.</summary>
    public static long ToMinorUnits(decimal amount)
        => (long)Math.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);

    public static bool CanStartPayment(OrderStatusType status)
        => status is OrderStatusType.Draft or OrderStatusType.PendingPayment;

    public static bool AmountMatches(decimal orderAmount, string orderCurrency, long stripeAmount, string stripeCurrency)
        => ToMinorUnits(orderAmount) == stripeAmount
           && string.Equals(orderCurrency, stripeCurrency, StringComparison.OrdinalIgnoreCase);
}
