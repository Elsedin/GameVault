using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Application.Modules.Sales.Orders.Queries.GetById;
using Market.Application.Modules.Sales.Payments.Commands.Start;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;
using Market.Domain.Entities.Sales;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Market.Tests.PaymentTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class StripeWebhookIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public StripeWebhookIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Webhook_Succeeded_MarksTransactionAndOrderPaid()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 21m, currencyCode: "BAM");
        var started = await StartPaymentAsync(customer, orderId);
        var admin = await _factory.GetAuthenticatedClientAsync();
        var pending = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");

        var response = await PostWebhookAsync(
            PaymentIntentEvent("payment_intent.succeeded", pending!.ProviderPaymentId!, 2100, "bam", "succeeded", null));

        var transaction = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(PaymentTransactionStatus.Succeeded, transaction!.Status);
        Assert.Equal(OrderStatusType.Paid, order!.Status);
        Assert.NotNull(order.PaidAtUtc);
    }

    [Fact]
    public async Task Webhook_PaymentFailed_MarksTransactionFailed_AndLeavesOrderUnpaid()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 13m, currencyCode: "BAM");
        var started = await StartPaymentAsync(customer, orderId);
        var admin = await _factory.GetAuthenticatedClientAsync();
        var pending = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");

        var response = await PostWebhookAsync(
            PaymentIntentEvent(
                "payment_intent.payment_failed",
                pending!.ProviderPaymentId!,
                1300,
                "bam",
                "requires_payment_method",
                "Your card was declined."));

        var transaction = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(PaymentTransactionStatus.Failed, transaction!.Status);
        Assert.Equal("Your card was declined.", transaction.FailureReason);
        Assert.Equal(OrderStatusType.PendingPayment, order!.Status);
    }

    [Fact]
    public async Task Webhook_InvalidSignature_IsRejected()
    {
        var payload = PaymentIntentEvent("payment_intent.succeeded", "pi_test_missing", 1000, "bam", "succeeded", null);
        var anonymous = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/Payments/webhook")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };
        request.Headers.TryAddWithoutValidation("Stripe-Signature", "t=1,v1=deadbeef");

        var response = await anonymous.SendAsync(request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private async Task<HttpResponseMessage> PostWebhookAsync(string payload)
    {
        var anonymous = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/Payments/webhook")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };
        request.Headers.TryAddWithoutValidation("Stripe-Signature", StripeWebhookSignature.Sign(payload));
        return await anonymous.SendAsync(request);
    }

    private static string PaymentIntentEvent(
        string type,
        string paymentIntentId,
        long amount,
        string currency,
        string status,
        string? failureMessage)
    {
        var errorJson = failureMessage is null
            ? "null"
            : $"{{\"message\":\"{failureMessage}\"}}";

        return $$"""
            {
              "id": "evt_test_{{Guid.NewGuid():N}}",
              "object": "event",
              "type": "{{type}}",
              "data": {
                "object": {
                  "id": "{{paymentIntentId}}",
                  "object": "payment_intent",
                  "amount": {{amount}},
                  "currency": "{{currency}}",
                  "status": "{{status}}",
                  "last_payment_error": {{errorJson}}
                }
              }
            }
            """;
    }

    private Task<HttpClient> CustomerClientAsync()
        => _factory.GetAuthenticatedClientAsync("nina.bijedic@email.com", "Customer123!");

    private static async Task<StartOrderPaymentCommandDto> StartPaymentAsync(HttpClient customer, int orderId)
    {
        var response = await customer.PostAsync($"/Payments/orders/{orderId}", null);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StartOrderPaymentCommandDto>())!;
    }

    private async Task<int> CheckoutAsync(HttpClient customer, decimal price, string currencyCode)
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var cart = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        foreach (var item in cart!)
            (await customer.DeleteAsync($"/CartItems/{item.Id}")).EnsureSuccessStatusCode();

        var productResponse = await admin.PostAsJsonAsync("/Products", new
        {
            Name = $"Webhook test {Guid.NewGuid():N}",
            PriceBam = price,
            IsPublished = true
        });
        productResponse.EnsureSuccessStatusCode();
        var productId = (await productResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];

        var addResponse = await customer.PostAsJsonAsync("/CartItems", new { ProductId = productId, Quantity = 1 });
        addResponse.EnsureSuccessStatusCode();

        var orderResponse = await customer.PostAsJsonAsync("/Orders", new { CurrencyCode = currencyCode });
        orderResponse.EnsureSuccessStatusCode();
        return (await orderResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
    }
}
