namespace Market.Application.Abstractions;

/// <summary>
/// Stripe PaymentIntent operations used by checkout payment.
/// Tests replace this with a fake so they never call Stripe.
/// </summary>
public interface IStripePaymentGateway
{
    Task<StripePaymentIntentResult> CreateAsync(
        long amountMinorUnits,
        string currencyCode,
        int orderId,
        string orderNumber,
        string idempotencyKey,
        CancellationToken ct);

    Task<StripePaymentIntentResult> GetAsync(string paymentIntentId, CancellationToken ct);

    Task<StripeRefundResult> RefundAsync(
        string paymentIntentId,
        long amountMinorUnits,
        string idempotencyKey,
        CancellationToken ct);
}

/// <summary>Stripe PaymentIntent fields the application needs.</summary>
public sealed record StripePaymentIntentResult(
    string Id,
    string ClientSecret,
    string Status,
    long AmountMinorUnits,
    string CurrencyCode,
    string? FailureMessage);

/// <summary>Stripe refund fields the application needs.</summary>
public sealed record StripeRefundResult(
    string Id,
    string PaymentIntentId,
    string Status,
    long AmountMinorUnits,
    string CurrencyCode,
    string? FailureMessage);
