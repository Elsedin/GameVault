namespace Market.Application.Abstractions;

/// <summary>
/// Verifies a Stripe webhook signature and reads the payment intent event.
/// Tests sign payloads locally and never call Stripe.
/// </summary>
public interface IStripeWebhookParser
{
    StripeWebhookEvent Parse(string payload, string signatureHeader);
}

/// <summary>Stripe webhook fields the application needs.</summary>
public sealed record StripeWebhookEvent(
    string Type,
    string? PaymentIntentId,
    long AmountMinorUnits,
    string CurrencyCode,
    string Status,
    string? FailureMessage,
    string? RefundId = null);
