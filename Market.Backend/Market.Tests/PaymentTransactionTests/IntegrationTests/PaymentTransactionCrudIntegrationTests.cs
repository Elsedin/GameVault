using Market.Application.Common;
using Market.Application.Modules.Sales.Orders.Queries.List;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.List;
using Market.Domain.Entities.Sales;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.PaymentTransactionTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class PaymentTransactionCrudIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public PaymentTransactionCrudIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_List_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();
        var response = await anonymous.GetAsync("/PaymentTransactions");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_List_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.GetAsync("/PaymentTransactions");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanCreateListGetUpdateAndSoftDelete()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var orderId = await GetFirstOrderIdAsync(admin);
        var token = Guid.NewGuid().ToString("N")[..8];

        var createResponse = await admin.PostAsJsonAsync("/PaymentTransactions", new
        {
            OrderId = orderId,
            Provider = "Demo",
            ProviderPaymentId = $"demo-{token}",
            Status = (int)PaymentTransactionStatus.Pending,
            CurrencyCode = "bam",
            Amount = 25m,
            ExchangeRateUsed = 1m,
            AmountBam = 25m
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        var id = created!["id"];

        var list = await admin.GetFromJsonAsync<PageResult<ListPaymentTransactionsQueryDto>>(
            $"/PaymentTransactions?search={token}&paging.page=1&paging.pageSize=10");
        Assert.NotNull(list);
        Assert.Contains(list!.Items, x => x.Id == id && x.CurrencyCode == "BAM");

        var dto = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{id}");
        Assert.NotNull(dto);
        Assert.Equal(25m, dto!.Amount);
        Assert.Equal(1m, dto.ExchangeRateUsed);

        var updateResponse = await admin.PutAsJsonAsync($"/PaymentTransactions/{id}", new
        {
            OrderId = orderId,
            Provider = "Demo",
            ProviderPaymentId = $"demo-{token}",
            Status = (int)PaymentTransactionStatus.Failed,
            CurrencyCode = "BAM",
            Amount = 25m,
            ExchangeRateUsed = 1m,
            AmountBam = 25m,
            FailureReason = "Card declined"
        });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var updated = await admin.GetFromJsonAsync<GetPaymentTransactionByIdQueryDto>(
            $"/PaymentTransactions/{id}");
        Assert.Equal(PaymentTransactionStatus.Failed, updated!.Status);
        Assert.Equal("Card declined", updated.FailureReason);

        var deleteResponse = await admin.DeleteAsync($"/PaymentTransactions/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var missing = await admin.GetAsync($"/PaymentTransactions/{id}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var afterDelete = await admin.GetFromJsonAsync<PageResult<ListPaymentTransactionsQueryDto>>(
            $"/PaymentTransactions?search={token}");
        Assert.DoesNotContain(afterDelete!.Items, x => x.Id == id);
    }

    [Fact]
    public async Task Post_InvalidCurrency_ReturnsFieldError()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var orderId = await GetFirstOrderIdAsync(admin);

        var response = await admin.PostAsJsonAsync("/PaymentTransactions", new
        {
            OrderId = orderId,
            Provider = "Demo",
            Status = (int)PaymentTransactionStatus.Pending,
            CurrencyCode = "USD",
            Amount = 10m,
            ExchangeRateUsed = 1m,
            AmountBam = 10m
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains(error!.Errors!, e => e.Field == "currencyCode");
    }

    [Fact]
    public async Task Get_List_Admin_SortsByColumn_AndKeepsSearchFilter()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var orderId = await GetFirstOrderIdAsync(admin);
        var token = Guid.NewGuid().ToString("N")[..8];

        await CreateBamTransactionAsync(admin, orderId, $"demo-{token}-c", 30m);
        await CreateBamTransactionAsync(admin, orderId, $"demo-{token}-a", 10m);
        await CreateBamTransactionAsync(admin, orderId, $"demo-{token}-b", 20m);

        var asc = await admin.GetFromJsonAsync<PageResult<ListPaymentTransactionsQueryDto>>(
            $"/PaymentTransactions?search={token}&sortBy=amount&sortDesc=false");
        var desc = await admin.GetFromJsonAsync<PageResult<ListPaymentTransactionsQueryDto>>(
            $"/PaymentTransactions?search={token}&sortBy=amount&sortDesc=true");
        var invalid = await admin.GetAsync("/PaymentTransactions?sortBy=unknownColumn");

        Assert.NotNull(asc);
        Assert.Equal([10m, 20m, 30m], asc!.Items.Select(x => x.Amount).ToArray());

        Assert.NotNull(desc);
        Assert.Equal([30m, 20m, 10m], desc!.Items.Select(x => x.Amount).ToArray());

        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    private static async Task CreateBamTransactionAsync(
        HttpClient admin,
        int orderId,
        string providerPaymentId,
        decimal amount)
    {
        var response = await admin.PostAsJsonAsync("/PaymentTransactions", new
        {
            OrderId = orderId,
            Provider = "Demo",
            ProviderPaymentId = providerPaymentId,
            Status = (int)PaymentTransactionStatus.Pending,
            CurrencyCode = "BAM",
            Amount = amount,
            ExchangeRateUsed = 1m,
            AmountBam = amount
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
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
