namespace Market.Application.Abstractions;

/// <summary>Stripe keys exposed to application handlers without referencing configuration types.</summary>
public interface IStripeSettings
{
    bool IsConfigured { get; }

    string PublishableKey { get; }
}
