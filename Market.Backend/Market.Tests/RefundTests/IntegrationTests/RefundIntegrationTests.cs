using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Application.Modules.Sales.Orders.Queries.GetById;
using Market.Application.Modules.Sales.Payments.Commands.Start;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;
using Market.Application.Modules.Sales.RefundRequests.Queries;
using Market.Domain.Entities.Sales;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Market.Tests.RefundTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class RefundIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public RefundIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateRefund_PaidOrder_SavesPendingRequestWithOriginalPaymentData()
    {
        var customer = await CustomerClientAsync();
        var orderId = await PayOrderAsync(customer, price: 22m, currencyCode: "EUR");

        var response = await customer.PostAsJsonAsync("/RefundRequests", new
        {
            OrderId = orderId,
            Reason = "The game does not start."
        });
        var created = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(created);

        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        var refund = await customer.GetFromJsonAsync<RefundRequestDto>($"/RefundRequests/orders/{orderId}");
        Assert.Equal(RefundRequestStatus.Pending, refund!.Status);
        Assert.Equal("EUR", refund.RefundCurrencyCode);
        Assert.Equal(order!.TotalAmount, refund.RefundAmount);
        Assert.Equal(order.ExchangeRateUsed, refund.ExchangeRateUsed);
        Assert.Equal("The game does not start.", refund.Reason);
    }

    [Fact]
    public async Task CreateRefund_SecondPendingRequest_ReturnsConflict()
    {
        var customer = await CustomerClientAsync();
        var orderId = await PayOrderAsync(customer, price: 18m, currencyCode: "BAM");
        (await customer.PostAsJsonAsync("/RefundRequests", new { OrderId = orderId, Reason = "First request." }))
            .EnsureSuccessStatusCode();

        var response = await customer.PostAsJsonAsync("/RefundRequests", new { OrderId = orderId, Reason = "Second request." });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateRefund_UnpaidOrder_ReturnsConflict()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 12m, currencyCode: "BAM");

        var response = await customer.PostAsJsonAsync("/RefundRequests", new { OrderId = orderId, Reason = "Changed my mind." });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateRefund_OtherCustomersOrder_ReturnsNotFound()
    {
        var customer = await CustomerClientAsync();
        var other = await _factory.GetAuthenticatedClientAsync("iris.memic@email.com", "Customer123!");
        var orderId = await PayOrderAsync(customer, price: 14m, currencyCode: "BAM");

        var response = await other.PostAsJsonAsync("/RefundRequests", new { OrderId = orderId, Reason = "Not my order." });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateRefund_AfterFourteenDays_ReturnsConflict()
    {
        var customer = await CustomerClientAsync();
        var orderId = await PayOrderAsync(customer, price: 16m, currencyCode: "BAM");

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var order = await db.Orders.FirstAsync(o => o.Id == orderId);
            order.PaidAtUtc = DateTime.UtcNow.AddDays(-15);
            await db.SaveChangesAsync();
        }

        var response = await customer.PostAsJsonAsync("/RefundRequests", new { OrderId = orderId, Reason = "Too late." });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task RejectRefund_LeavesOrderPaid()
    {
        var customer = await CustomerClientAsync();
        var orderId = await PayOrderAsync(customer, price: 17m, currencyCode: "BAM");
        var created = await CreateRefundAsync(customer, orderId, "Please refund.");
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsync($"/RefundRequests/{created}/reject", null);
        var refund = await customer.GetFromJsonAsync<RefundRequestDto>($"/RefundRequests/orders/{orderId}");
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(RefundRequestStatus.Rejected, refund!.Status);
        Assert.Equal(OrderStatusType.Paid, order!.Status);
    }

    [Fact]
    public async Task ApproveRefund_SucceededStripeRefund_MarksOrderRefunded()
    {
        var customer = await CustomerClientAsync();
        var orderId = await PayOrderAsync(customer, price: 19m, currencyCode: "BAM");
        var created = await CreateRefundAsync(customer, orderId, "Please refund.");
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsync($"/RefundRequests/{created}/approve", null);
        var approved = await response.Content.ReadFromJsonAsync<RefundRequestDto>();
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(RefundRequestStatus.Completed, approved!.Status);
        Assert.StartsWith("re_test_", approved.ProviderRefundId);
        Assert.Equal(OrderStatusType.Refunded, order!.Status);
    }

    [Fact]
    public async Task ApproveRefund_PendingStripeRefund_CompletesAfterWebhook()
    {
        _factory.Stripe.HoldRefundsPending = true;
        try
        {
            var customer = await CustomerClientAsync();
            var orderId = await PayOrderAsync(customer, price: 20m, currencyCode: "BAM");
            var created = await CreateRefundAsync(customer, orderId, "Please refund.");
            var admin = await _factory.GetAuthenticatedClientAsync();

            var approveResponse = await admin.PostAsync($"/RefundRequests/{created}/approve", null);
            var approved = await approveResponse.Content.ReadFromJsonAsync<RefundRequestDto>();
            var paidOrder = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

            Assert.Equal(RefundRequestStatus.Approved, approved!.Status);
            Assert.Equal(OrderStatusType.Paid, paidOrder!.Status);

            _factory.Stripe.CompleteRefund(approved.ProviderRefundId!);
            var webhook = await PostWebhookAsync(RefundEvent(
                "refund.updated",
                approved.ProviderRefundId!,
                await PaymentIntentIdAsync(admin, orderId),
                2000,
                "bam",
                "succeeded"));

            var refund = await customer.GetFromJsonAsync<RefundRequestDto>($"/RefundRequests/orders/{orderId}");
            var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

            Assert.Equal(HttpStatusCode.OK, webhook.StatusCode);
            Assert.Equal(RefundRequestStatus.Completed, refund!.Status);
            Assert.Equal(OrderStatusType.Refunded, order!.Status);
        }
        finally
        {
            _factory.Stripe.HoldRefundsPending = false;
        }
    }

    private Task<HttpClient> CustomerClientAsync()
        => _factory.GetAuthenticatedClientAsync("nina.bijedic@email.com", "Customer123!");

    private static async Task<int> CreateRefundAsync(HttpClient customer, int orderId, string reason)
    {
        var response = await customer.PostAsJsonAsync("/RefundRequests", new { OrderId = orderId, Reason = reason });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
    }

    private async Task<int> PayOrderAsync(HttpClient customer, decimal price, string currencyCode)
    {
        var orderId = await CheckoutAsync(customer, price, currencyCode);
        var startResponse = await customer.PostAsync($"/Payments/orders/{orderId}", null);
        startResponse.EnsureSuccessStatusCode();
        var started = (await startResponse.Content.ReadFromJsonAsync<StartOrderPaymentCommandDto>())!;

        var admin = await _factory.GetAuthenticatedClientAsync();
        var pending = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");
        _factory.Stripe.Succeed(pending!.ProviderPaymentId!);
        (await customer.PostAsync($"/Payments/{started.TransactionId}/confirm", null)).EnsureSuccessStatusCode();
        return orderId;
    }

    private async Task<string> PaymentIntentIdAsync(HttpClient admin, int orderId)
    {
        var list = await admin.GetFromJsonAsync<Market.Application.Common.PageResult<Market.Application.Modules.Sales.PaymentTransactions.Queries.List.ListPaymentTransactionsQueryDto>>(
            $"/PaymentTransactions?orderId={orderId}");
        return list!.Items.First(x => x.Status == PaymentTransactionStatus.Succeeded).ProviderPaymentId!;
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

    private static string RefundEvent(
        string type,
        string refundId,
        string paymentIntentId,
        long amount,
        string currency,
        string status)
    {
        return $$"""
            {
              "id": "evt_test_{{Guid.NewGuid():N}}",
              "object": "event",
              "type": "{{type}}",
              "data": {
                "object": {
                  "id": "{{refundId}}",
                  "object": "refund",
                  "amount": {{amount}},
                  "currency": "{{currency}}",
                  "status": "{{status}}",
                  "payment_intent": "{{paymentIntentId}}"
                }
              }
            }
            """;
    }

    private async Task<int> CheckoutAsync(HttpClient customer, decimal price, string currencyCode)
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var cart = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        foreach (var item in cart!)
            (await customer.DeleteAsync($"/CartItems/{item.Id}")).EnsureSuccessStatusCode();

        var productResponse = await admin.PostAsJsonAsync("/Products", new
        {
            Name = $"Refund test {Guid.NewGuid():N}",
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
