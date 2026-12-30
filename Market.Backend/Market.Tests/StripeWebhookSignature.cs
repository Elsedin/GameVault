using System.Security.Cryptography;
using System.Text;

namespace Market.Tests;

/// <summary>Builds a Stripe-Signature header for webhook tests. Does not call Stripe.</summary>
public static class StripeWebhookSignature
{
    public const string TestSecret = "whsec_test_integration";

    public static string Sign(string payload, string secret = TestSecret)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var signedPayload = $"{timestamp}.{payload}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signedPayload));
        var signature = Convert.ToHexString(hash).ToLowerInvariant();
        return $"t={timestamp},v1={signature}";
    }
}
