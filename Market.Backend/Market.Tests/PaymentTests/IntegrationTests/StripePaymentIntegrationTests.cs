using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Application.Modules.Sales.Orders.Queries.GetById;
using Market.Application.Modules.Sales.Payments.Commands.Confirm;
using Market.Application.Modules.Sales.Payments.Commands.Start;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;
using Market.Domain.Entities.Sales;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.PaymentTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class StripePaymentIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public StripePaymentIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task StartPayment_CreatesPendingTransaction_WithOrderAmountAndCurrency()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 19.56m, currencyCode: "EUR");

        var response = await customer.PostAsync($"/Payments/orders/{orderId}", null);
        var started = await response.Content.ReadFromJsonAsync<StartOrderPaymentCommandDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(started);
        Assert.Equal(orderId, started!.OrderId);
        Assert.Equal(10.00m, started.Amount);
        Assert.Equal("EUR", started.CurrencyCode);
        Assert.Equal("pk_test_integration", started.PublishableKey);
        Assert.False(string.IsNullOrWhiteSpace(started.ClientSecret));

        var admin = await _factory.GetAuthenticatedClientAsync();
        var transaction = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");

        Assert.Equal(PaymentTransactionStatus.Pending, transaction!.Status);
        Assert.Equal("Stripe", transaction.Provider);
        Assert.Equal(10.00m, transaction.Amount);
        Assert.Equal("EUR", transaction.CurrencyCode);
        Assert.Equal(19.56m, transaction.AmountBam);
        Assert.StartsWith("pi_test_", transaction.ProviderPaymentId);

        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        Assert.Equal(OrderStatusType.PendingPayment, order!.Status);
    }

    [Fact]
    public async Task ConfirmPayment_Succeeded_MarksTransactionAndOrderPaid()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 20m, currencyCode: "BAM");
        var started = await StartPaymentAsync(customer, orderId);

        var admin = await _factory.GetAuthenticatedClientAsync();
        var pending = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");
        _factory.Stripe.Succeed(pending!.ProviderPaymentId!);

        var response = await customer.PostAsync($"/Payments/{started.TransactionId}/confirm", null);
        var confirmed = await response.Content.ReadFromJsonAsync<ConfirmOrderPaymentCommandDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(PaymentTransactionStatus.Succeeded, confirmed!.TransactionStatus);
        Assert.Equal(OrderStatusType.Paid, confirmed.OrderStatus);

        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        Assert.Equal(OrderStatusType.Paid, order!.Status);
        Assert.NotNull(order.PaidAtUtc);
    }

    [Fact]
    public async Task StartPayment_PaidOrder_ReturnsConflict()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 15m, currencyCode: "BAM");
        var started = await StartPaymentAsync(customer, orderId);
        var admin = await _factory.GetAuthenticatedClientAsync();
        var pending = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");
        _factory.Stripe.Succeed(pending!.ProviderPaymentId!);
        (await customer.PostAsync($"/Payments/{started.TransactionId}/confirm", null)).EnsureSuccessStatusCode();

        var response = await customer.PostAsync($"/Payments/orders/{orderId}", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task StartPayment_OtherUsersOrder_ReturnsNotFound()
    {
        var customer = await CustomerClientAsync();
        var other = await _factory.GetAuthenticatedClientAsync("iris.memic@email.com", "Customer123!");
        var orderId = await CheckoutAsync(customer, price: 12m, currencyCode: "BAM");

        var response = await other.PostAsync($"/Payments/orders/{orderId}", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ChangeCurrency_WhilePaymentPending_ReturnsConflict()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 18m, currencyCode: "BAM");
        await StartPaymentAsync(customer, orderId);

        var response = await customer.PutAsJsonAsync($"/Orders/{orderId}/currency", new { CurrencyCode = "EUR" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        Assert.Equal("BAM", order!.CurrencyCode);
    }

    [Fact]
    public async Task ConfirmPayment_FailedCard_MarksTransactionFailed_AndLeavesOrderUnpaid()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 14m, currencyCode: "BAM");
        var started = await StartPaymentAsync(customer, orderId);
        var admin = await _factory.GetAuthenticatedClientAsync();
        var pending = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");
        _factory.Stripe.Fail(pending!.ProviderPaymentId!, "Your card was declined.");

        var response = await customer.PostAsync($"/Payments/{started.TransactionId}/confirm", null);
        var confirmed = await response.Content.ReadFromJsonAsync<ConfirmOrderPaymentCommandDto>();
        var transaction = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{started.TransactionId}");
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(PaymentTransactionStatus.Failed, confirmed!.TransactionStatus);
        Assert.Equal("Your card was declined.", transaction!.FailureReason);
        Assert.Equal(OrderStatusType.PendingPayment, order!.Status);
    }

    [Fact]
    public async Task StartPayment_AfterFailedCard_CreatesNewPendingTransaction()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 16m, currencyCode: "BAM");
        var first = await StartPaymentAsync(customer, orderId);
        var admin = await _factory.GetAuthenticatedClientAsync();
        var pending = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{first.TransactionId}");
        _factory.Stripe.Fail(pending!.ProviderPaymentId!, "Your card was declined.");
        (await customer.PostAsync($"/Payments/{first.TransactionId}/confirm", null)).EnsureSuccessStatusCode();

        var retry = await StartPaymentAsync(customer, orderId);
        var retried = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{retry.TransactionId}");
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.NotEqual(first.TransactionId, retry.TransactionId);
        Assert.Equal(PaymentTransactionStatus.Pending, retried!.Status);
        Assert.Equal(OrderStatusType.PendingPayment, order!.Status);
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
            Name = $"Payment test {Guid.NewGuid():N}",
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
