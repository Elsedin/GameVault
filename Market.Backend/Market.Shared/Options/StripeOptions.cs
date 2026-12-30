namespace Market.Shared.Options;

/// <summary>
/// "Stripe" section. Keys stay outside the repository (user-secrets or environment variables).
/// Empty keys are allowed: the rest of the application runs, and starting a payment returns 409.
/// </summary>
public sealed class StripeOptions
{
    public const string SectionName = "Stripe";

    /// <summary>Secret key (<c>sk_test_...</c>). Used only by the backend.</summary>
    public string SecretKey { get; init; } = string.Empty;

    /// <summary>Publishable key (<c>pk_test_...</c>). Returned to the browser for the card form.</summary>
    public string PublishableKey { get; init; } = string.Empty;

    /// <summary>Webhook signing secret (<c>whsec_...</c>). Used only by the backend.</summary>
    public string WebhookSecret { get; init; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(SecretKey) && !string.IsNullOrWhiteSpace(PublishableKey);

    public bool IsWebhookConfigured => !string.IsNullOrWhiteSpace(WebhookSecret);
}
