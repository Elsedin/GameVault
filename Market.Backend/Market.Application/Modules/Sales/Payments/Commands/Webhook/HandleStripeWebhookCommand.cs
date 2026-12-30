namespace Market.Application.Modules.Sales.Payments.Commands.Webhook;

/// <summary>Applies a signed Stripe webhook to the matching payment transaction.</summary>
public sealed class HandleStripeWebhookCommand : IRequest
{
    public string Payload { get; set; } = string.Empty;

    public string SignatureHeader { get; set; } = string.Empty;
}
