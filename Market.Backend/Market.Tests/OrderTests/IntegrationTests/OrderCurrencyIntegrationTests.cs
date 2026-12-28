using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Application.Modules.Sales.Orders.Queries.GetById;
using Market.Domain.Entities.Sales;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.OrderTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class OrderCurrencyIntegrationTests
{
    // 1 EUR = 1.95583 KM (seeded rate) → 1 KM = 0.511292 EUR
    private const decimal BamToEurRate = 0.511292m;

    private readonly CustomWebApplicationFactory<Program> _factory;

    public OrderCurrencyIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Checkout_InEur_SavesEurTotal_RateAndBamTotal()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 19.56m, currencyCode: "EUR");

        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.Equal("EUR", order!.CurrencyCode);
        Assert.Equal(BamToEurRate, order.ExchangeRateUsed);
        Assert.Equal(10.00m, order.TotalAmount);
        Assert.Equal(19.56m, order.TotalAmountBam);
    }

    [Fact]
    public async Task Checkout_UnsupportedCurrency_ReturnsBadRequest()
    {
        var customer = await CustomerClientAsync();

        var response = await customer.PostAsJsonAsync("/Orders", new { CurrencyCode = "USD" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ChangeCurrency_UnpaidOrder_RecalculatesTotalWithCurrentRate()
    {
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 19.56m, currencyCode: "BAM");

        var toEur = await customer.PutAsJsonAsync($"/Orders/{orderId}/currency", new { CurrencyCode = "EUR" });
        var inEur = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.Equal(HttpStatusCode.NoContent, toEur.StatusCode);
        Assert.Equal("EUR", inEur!.CurrencyCode);
        Assert.Equal(BamToEurRate, inEur.ExchangeRateUsed);
        Assert.Equal(10.00m, inEur.TotalAmount);
        Assert.Equal(19.56m, inEur.TotalAmountBam);

        var toBam = await customer.PutAsJsonAsync($"/Orders/{orderId}/currency", new { CurrencyCode = "BAM" });
        var inBam = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.Equal(HttpStatusCode.NoContent, toBam.StatusCode);
        Assert.Equal("BAM", inBam!.CurrencyCode);
        Assert.Equal(1m, inBam.ExchangeRateUsed);
        Assert.Equal(19.56m, inBam.TotalAmount);
    }

    [Fact]
    public async Task ChangeCurrency_PaidOrder_ReturnsConflict_AndKeepsCurrency()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        var orderId = await CheckoutAsync(customer, price: 20m, currencyCode: "BAM");
        await ChangeStatusAsync(admin, orderId, OrderStatusType.PendingPayment);
        await ChangeStatusAsync(admin, orderId, OrderStatusType.Paid);

        var response = await customer.PutAsJsonAsync($"/Orders/{orderId}/currency", new { CurrencyCode = "EUR" });
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("BAM", order!.CurrencyCode);
        Assert.Equal(20m, order.TotalAmount);
    }

    [Fact]
    public async Task ChangeCurrency_OtherUsersOrder_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        var otherCustomer = await _factory.GetAuthenticatedClientAsync("iris.memic@email.com", "Customer123!");
        var orderId = await CheckoutAsync(customer, price: 15m, currencyCode: "BAM");

        var response = await otherCustomer.PutAsJsonAsync($"/Orders/{orderId}/currency", new { CurrencyCode = "EUR" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var order = await admin.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        Assert.Equal("BAM", order!.CurrencyCode);
    }

    private Task<HttpClient> CustomerClientAsync()
    {
        return _factory.GetAuthenticatedClientAsync("nina.bijedic@email.com", "Customer123!");
    }

    /// <summary>Empties the active cart, adds one new product and checks out in <paramref name="currencyCode"/>.</summary>
    private async Task<int> CheckoutAsync(HttpClient customer, decimal price, string currencyCode)
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var cart = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        foreach (var item in cart!)
        {
            (await customer.DeleteAsync($"/CartItems/{item.Id}")).EnsureSuccessStatusCode();
        }

        var productResponse = await admin.PostAsJsonAsync("/Products", new
        {
            Name = $"Currency test {Guid.NewGuid():N}",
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

    private static async Task ChangeStatusAsync(HttpClient admin, int orderId, OrderStatusType status)
    {
        var response = await admin.PutAsJsonAsync($"/Orders/{orderId}/change-status", new { NewStatus = status });
        response.EnsureSuccessStatusCode();
    }
}
