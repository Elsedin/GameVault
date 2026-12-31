using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Application.Modules.Sales.Payments.Commands.Start;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Market.Tests.RefundTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class RefundRequestReportIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public RefundRequestReportIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Report_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/RefundRequests/report?id=1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_Customer_ReturnsForbidden()
    {
        var customer = await CustomerClientAsync();

        var response = await customer.GetAsync("/RefundRequests/report?id=1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_MissingParams_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync("/RefundRequests/report");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_DateFromAfterDateTo_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync(
            "/RefundRequests/report?dateFrom=2026-12-22&dateTo=2026-12-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_UnknownId_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync("/RefundRequests/report?id=999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("was not found", error!.Message);
    }

    [Fact]
    public async Task Get_Report_ById_Admin_ReturnsPdf()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateRefundRequestAsync();

        var response = await admin.GetAsync($"/RefundRequests/report?id={id}");
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.True(bytes.Length > 4);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(bytes, 0, 4));
    }

    [Fact]
    public async Task Get_Report_ByDates_Admin_ReturnsPdf()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        await CreateRefundRequestAsync();

        var from = DateTime.UtcNow.Date.AddDays(-1).ToString("yyyy-MM-dd");
        var to = DateTime.UtcNow.Date.AddDays(1).ToString("yyyy-MM-dd");
        var response = await admin.GetAsync($"/RefundRequests/report?dateFrom={from}&dateTo={to}");
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(bytes, 0, 4));
    }

    [Fact]
    public async Task Get_Report_EmptyPeriod_Admin_StillReturnsPdf()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync(
            "/RefundRequests/report?dateFrom=2000-01-01&dateTo=2000-01-02");
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(bytes, 0, 4));
    }

    private Task<HttpClient> CustomerClientAsync()
        => _factory.GetAuthenticatedClientAsync("nina.bijedic@email.com", "Customer123!");

    private async Task<int> CreateRefundRequestAsync()
    {
        var customer = await CustomerClientAsync();
        var orderId = await PayOrderAsync(customer);
        var response = await customer.PostAsJsonAsync("/RefundRequests", new
        {
            OrderId = orderId,
            Reason = "PDF report test."
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
    }

    private async Task<int> PayOrderAsync(HttpClient customer)
    {
        var orderId = await CheckoutAsync(customer);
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

    private async Task<int> CheckoutAsync(HttpClient customer)
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var cart = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        foreach (var item in cart!)
            (await customer.DeleteAsync($"/CartItems/{item.Id}")).EnsureSuccessStatusCode();

        var productResponse = await admin.PostAsJsonAsync("/Products", new
        {
            Name = $"Refund PDF {Guid.NewGuid():N}",
            PriceBam = 21m,
            IsPublished = true
        });
        productResponse.EnsureSuccessStatusCode();
        var productId = (await productResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];

        (await customer.PostAsJsonAsync("/CartItems", new { ProductId = productId, Quantity = 1 }))
            .EnsureSuccessStatusCode();

        var orderResponse = await customer.PostAsJsonAsync("/Orders", new { CurrencyCode = "BAM" });
        orderResponse.EnsureSuccessStatusCode();
        return (await orderResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
    }
}
