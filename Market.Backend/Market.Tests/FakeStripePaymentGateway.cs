using Market.Application.Abstractions;
using Market.Application.Modules.Sales.Payments;

namespace Market.Tests;

/// <summary>In-memory Stripe stand-in. Integration tests never call the real Stripe API.</summary>
public sealed class FakeStripePaymentGateway : IStripePaymentGateway
{
    private readonly Dictionary<string, StripePaymentIntentResult> _intents = new();
    private readonly Dictionary<string, StripeRefundResult> _refunds = new();
    private int _nextId = 1;
    private int _nextRefundId = 1;

    /// <summary>When true, refunds stay pending until CompleteRefund is called.</summary>
    public bool HoldRefundsPending { get; set; }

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

    public Task<StripeRefundResult> RefundAsync(
        string paymentIntentId,
        long amountMinorUnits,
        string idempotencyKey,
        CancellationToken ct)
    {
        if (!_intents.TryGetValue(paymentIntentId, out var intent))
            throw new InvalidOperationException($"Unknown fake payment intent {paymentIntentId}.");

        var id = $"re_test_{_nextRefundId++}";
        var refund = new StripeRefundResult(
            id,
            paymentIntentId,
            HoldRefundsPending ? StripePaymentRules.RefundStatusPending : StripePaymentRules.RefundStatusSucceeded,
            amountMinorUnits,
            intent.CurrencyCode,
            null);

        _refunds[id] = refund;
        return Task.FromResult(refund);
    }

    public void CompleteRefund(string refundId)
    {
        var current = _refunds[refundId];
        _refunds[refundId] = current with { Status = StripePaymentRules.RefundStatusSucceeded };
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
