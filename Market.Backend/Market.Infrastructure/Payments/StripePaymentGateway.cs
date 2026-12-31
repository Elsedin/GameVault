using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Shared.Options;
using Microsoft.Extensions.Options;
using Stripe;

namespace Market.Infrastructure.Payments;

public sealed class StripePaymentGateway(IOptions<StripeOptions> options) : IStripePaymentGateway
{
    public async Task<StripePaymentIntentResult> CreateAsync(
        long amountMinorUnits,
        string currencyCode,
        int orderId,
        string orderNumber,
        string idempotencyKey,
        CancellationToken ct)
    {
        var client = CreateClient();
        var service = new PaymentIntentService(client);

        try
        {
            var intent = await service.CreateAsync(
                new PaymentIntentCreateOptions
                {
                    Amount = amountMinorUnits,
                    Currency = currencyCode.ToLowerInvariant(),
                    AllowedPaymentMethodTypes = ["card"],
                    Description = orderNumber,
                    Metadata = new Dictionary<string, string>
                    {
                        ["orderId"] = orderId.ToString(),
                        ["orderNumber"] = orderNumber
                    }
                },
                new RequestOptions
                {
                    IdempotencyKey = idempotencyKey
                },
                ct);

            return Map(intent);
        }
        catch (StripeException ex)
        {
            throw new MarketBusinessRuleException(
                "payment.stripe.error",
                ex.StripeError?.Message ?? "Stripe could not start the payment.");
        }
    }

    public async Task<StripePaymentIntentResult> GetAsync(string paymentIntentId, CancellationToken ct)
    {
        var client = CreateClient();
        var service = new PaymentIntentService(client);

        try
        {
            var intent = await service.GetAsync(paymentIntentId, cancellationToken: ct);
            return Map(intent);
        }
        catch (StripeException ex)
        {
            throw new MarketBusinessRuleException(
                "payment.stripe.error",
                ex.StripeError?.Message ?? "Stripe could not read the payment.");
        }
    }

    public async Task<StripeRefundResult> RefundAsync(
        string paymentIntentId,
        long amountMinorUnits,
        string idempotencyKey,
        CancellationToken ct)
    {
        var client = CreateClient();
        var service = new RefundService(client);

        try
        {
            var refund = await service.CreateAsync(
                new RefundCreateOptions
                {
                    PaymentIntent = paymentIntentId,
                    Amount = amountMinorUnits,
                    Reason = "requested_by_customer"
                },
                new RequestOptions
                {
                    IdempotencyKey = idempotencyKey
                },
                ct);

            return MapRefund(refund);
        }
        catch (StripeException ex)
        {
            throw new MarketBusinessRuleException(
                "refund.stripe.error",
                ex.StripeError?.Message ?? "Stripe could not start the refund.");
        }
    }

    private StripeClient CreateClient()
    {
        var secretKey = options.Value.SecretKey;
        if (string.IsNullOrWhiteSpace(secretKey))
        {
            throw new MarketBusinessRuleException(
                "payment.stripe.notConfigured",
                "Stripe is not configured. Set Stripe:SecretKey and Stripe:PublishableKey.");
        }

        return new StripeClient(secretKey);
    }

    private static StripePaymentIntentResult Map(PaymentIntent intent)
    {
        return new StripePaymentIntentResult(
            intent.Id,
            intent.ClientSecret,
            intent.Status,
            intent.Amount,
            intent.Currency,
            intent.LastPaymentError?.Message);
    }

    private static StripeRefundResult MapRefund(Refund refund)
    {
        return new StripeRefundResult(
            refund.Id,
            refund.PaymentIntentId ?? string.Empty,
            refund.Status,
            refund.Amount,
            refund.Currency,
            refund.FailureReason);
    }
}
