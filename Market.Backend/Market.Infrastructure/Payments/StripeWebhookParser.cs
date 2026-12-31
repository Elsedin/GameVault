using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Shared.Options;
using Microsoft.Extensions.Options;
using Stripe;

namespace Market.Infrastructure.Payments;

public sealed class StripeWebhookParser(IOptions<StripeOptions> options) : IStripeWebhookParser
{
    public StripeWebhookEvent Parse(string payload, string signatureHeader)
    {
        var secret = options.Value.WebhookSecret;
        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new MarketBusinessRuleException(
                "payment.stripe.webhookNotConfigured",
                "Stripe webhook is not configured. Set Stripe:WebhookSecret.");
        }

        if (string.IsNullOrWhiteSpace(signatureHeader))
        {
            throw new MarketBusinessRuleException(
                "payment.webhook.invalidSignature",
                "Stripe webhook signature is missing.");
        }

        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(
                payload,
                signatureHeader,
                secret,
                throwOnApiVersionMismatch: false);
        }
        catch (Exception ex) when (ex is StripeException or ArgumentException)
        {
            throw new MarketBusinessRuleException(
                "payment.webhook.invalidSignature",
                "Stripe webhook signature is invalid.");
        }

        if (stripeEvent.Data.Object is PaymentIntent intent)
        {
            return new StripeWebhookEvent(
                stripeEvent.Type,
                intent.Id,
                intent.Amount,
                intent.Currency,
                intent.Status,
                intent.LastPaymentError?.Message);
        }

        if (stripeEvent.Data.Object is Refund refund)
        {
            return new StripeWebhookEvent(
                stripeEvent.Type,
                refund.PaymentIntentId,
                refund.Amount,
                refund.Currency ?? string.Empty,
                refund.Status ?? string.Empty,
                refund.FailureReason,
                refund.Id);
        }

        return new StripeWebhookEvent(stripeEvent.Type, null, 0, string.Empty, string.Empty, null);
    }
}
