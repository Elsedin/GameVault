using Market.Application.Abstractions;
using Market.Application.Modules.Sales.Payments;

namespace Market.Tests;

/// <summary>In-memory Stripe stand-in. Integration tests never call the real Stripe API.</summary>
public sealed class FakeStripePaymentGateway : IStripePaymentGateway
{
    private readonly Dictionary<string, StripePaymentIntentResult> _intents = new();
    private int _nextId = 1;

    public Task<StripePaymentIntentResult> CreateAsync(
        long amountMinorUnits,
        string currencyCode,
        int orderId,
        string orderNumber,
        string idempotencyKey,
        CancellationToken ct)
    {
        var id = $"pi_test_{_nextId++}";
        var intent = new StripePaymentIntentResult(
            id,
            $"{id}_secret",
            "requires_payment_method",
            amountMinorUnits,
            currencyCode.ToLowerInvariant(),
            null);

        _intents[id] = intent;
        return Task.FromResult(intent);
    }

    public Task<StripePaymentIntentResult> GetAsync(string paymentIntentId, CancellationToken ct)
    {
        if (!_intents.TryGetValue(paymentIntentId, out var intent))
            throw new InvalidOperationException($"Unknown fake payment intent {paymentIntentId}.");

        return Task.FromResult(intent);
    }

    public void Succeed(string paymentIntentId)
        => SetStatus(paymentIntentId, StripePaymentRules.StatusSucceeded, null);

    public void Fail(string paymentIntentId, string message)
        => SetStatus(paymentIntentId, StripePaymentRules.StatusRequiresPaymentMethod, message);

    private void SetStatus(string paymentIntentId, string status, string? failureMessage)
    {
        var current = _intents[paymentIntentId];
        _intents[paymentIntentId] = current with { Status = status, FailureMessage = failureMessage };
    }
}
