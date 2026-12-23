using Market.Application.Common;
using Market.Application.Modules.Sales.Orders.Queries.List;
using Market.Domain.Entities.Sales;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Market.Tests.PaymentTransactionTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class PaymentTransactionReportIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public PaymentTransactionReportIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Report_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/PaymentTransactions/report?id=1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.GetAsync("/PaymentTransactions/report?id=1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_MissingParams_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync("/PaymentTransactions/report");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_DateFromAfterDateTo_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync(
            "/PaymentTransactions/report?dateFrom=2026-12-22&dateTo=2026-12-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_UnknownId_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync("/PaymentTransactions/report?id=999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("was not found", error!.Message);
    }

    [Fact]
    public async Task Get_Report_ById_Admin_ReturnsPdf()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateTransactionAsync(admin);

        var response = await admin.GetAsync($"/PaymentTransactions/report?id={id}");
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
        await CreateTransactionAsync(admin);

        var from = DateTime.UtcNow.Date.AddDays(-1).ToString("yyyy-MM-dd");
        var to = DateTime.UtcNow.Date.AddDays(1).ToString("yyyy-MM-dd");
        var response = await admin.GetAsync($"/PaymentTransactions/report?dateFrom={from}&dateTo={to}");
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
            "/PaymentTransactions/report?dateFrom=2000-01-01&dateTo=2000-01-02");
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(bytes, 0, 4));
    }

    private async Task<int> CreateTransactionAsync(HttpClient admin)
    {
        var orderId = await GetFirstOrderIdAsync(admin);
        var token = Guid.NewGuid().ToString("N")[..8];

        var createResponse = await admin.PostAsJsonAsync("/PaymentTransactions", new
        {
            OrderId = orderId,
            Provider = "Demo",
            ProviderPaymentId = $"pdf-{token}",
            Status = (int)PaymentTransactionStatus.Pending,
            CurrencyCode = "BAM",
            Amount = 25m,
            ExchangeRateUsed = 1m,
            AmountBam = 25m
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return created!["id"];
    }

    private static async Task<int> GetFirstOrderIdAsync(HttpClient admin)
    {
        var orders = await admin.GetFromJsonAsync<PageResult<ListOrdersQueryDto>>(
            "/Orders?paging.page=1&paging.pageSize=1");
        Assert.NotNull(orders);
        Assert.NotEmpty(orders!.Items);
        return orders.Items[0].Id;
    }
}
