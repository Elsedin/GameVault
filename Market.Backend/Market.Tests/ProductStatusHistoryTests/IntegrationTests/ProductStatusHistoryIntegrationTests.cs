using Market.Application.Common;
using Market.Application.Modules.Catalog.ProductStatusHistories.Queries.GetById;
using Market.Application.Modules.Catalog.ProductStatusHistories.Queries.List;
using Market.Domain.Entities.Catalog;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.ProductStatusHistoryTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class ProductStatusHistoryIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ProductStatusHistoryIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_List_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/ProductStatusHistories");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_List_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.GetAsync("/ProductStatusHistories");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_ById_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/ProductStatusHistories/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_ById_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.GetAsync("/ProductStatusHistories/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_Product_WritesInitialHistoryRow()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"History create {Guid.NewGuid():N}";
        var productId = await CreateProductAsync(admin, name, isPublished: false, reason: "Created as draft");

        var list = await admin.GetFromJsonAsync<PageResult<ListProductStatusHistoriesQueryDto>>(
            $"/ProductStatusHistories?productId={productId}");

        Assert.NotNull(list);
        var row = Assert.Single(list!.Items);
        Assert.Equal(productId, row.ProductId);
        Assert.Equal(name, row.ProductName);
        Assert.Equal(ProductStatus.Draft, row.FromStatus);
        Assert.Equal(ProductStatus.Draft, row.ToStatus);
        Assert.Equal("Created as draft", row.Reason);
        Assert.False(string.IsNullOrWhiteSpace(row.ChangedByUserName));
    }

    [Fact]
    public async Task Put_Product_StatusChange_WritesHistory_NoChange_DoesNot()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"History update {Guid.NewGuid():N}";
        var productId = await CreateProductAsync(admin, name, isPublished: true);

        var sameStatus = await admin.PutAsJsonAsync($"/Products/{productId}", new
        {
            Name = name,
            PriceBam = 10m,
            IsPublished = true
        });
        sameStatus.EnsureSuccessStatusCode();

        var afterSame = await admin.GetFromJsonAsync<PageResult<ListProductStatusHistoriesQueryDto>>(
            $"/ProductStatusHistories?productId={productId}");
        Assert.Single(afterSame!.Items);

        var changed = await admin.PutAsJsonAsync($"/Products/{productId}", new
        {
            Name = name,
            PriceBam = 10m,
            IsPublished = false,
            Status = (int)ProductStatus.Suspended,
            StatusChangeReason = "Taken off sale"
        });
        changed.EnsureSuccessStatusCode();

        var afterChange = await admin.GetFromJsonAsync<PageResult<ListProductStatusHistoriesQueryDto>>(
            $"/ProductStatusHistories?productId={productId}");

        Assert.Equal(2, afterChange!.TotalItems);
        Assert.Equal(ProductStatus.Published, afterChange.Items[0].FromStatus);
        Assert.Equal(ProductStatus.Suspended, afterChange.Items[0].ToStatus);
        Assert.Equal("Taken off sale", afterChange.Items[0].Reason);
    }

    [Fact]
    public async Task Get_List_Admin_FiltersByStatusAndDates_AndPages()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"History filter {Guid.NewGuid():N}";
        var productId = await CreateProductAsync(admin, name, isPublished: true);

        var suspend = await admin.PutAsJsonAsync($"/Products/{productId}", new
        {
            Name = name,
            PriceBam = 10m,
            IsPublished = false,
            Status = (int)ProductStatus.Suspended,
            StatusChangeReason = "Filter test"
        });
        suspend.EnsureSuccessStatusCode();

        var from = DateTime.UtcNow.Date.AddDays(-1).ToString("yyyy-MM-dd");
        var to = DateTime.UtcNow.Date.AddDays(1).ToString("yyyy-MM-dd");

        var paged = await admin.GetFromJsonAsync<PageResult<ListProductStatusHistoriesQueryDto>>(
            $"/ProductStatusHistories?productId={productId}&paging.page=1&paging.pageSize=1");
        var suspended = await admin.GetFromJsonAsync<PageResult<ListProductStatusHistoriesQueryDto>>(
            $"/ProductStatusHistories?productId={productId}&toStatus={(int)ProductStatus.Suspended}&dateFrom={from}&dateTo={to}");
        var invalidDates = await admin.GetAsync(
            $"/ProductStatusHistories?dateFrom={to}&dateTo={from}");

        Assert.NotNull(paged);
        Assert.Equal(2, paged!.TotalItems);
        Assert.Single(paged.Items);

        Assert.NotNull(suspended);
        Assert.Single(suspended!.Items);
        Assert.Equal(ProductStatus.Suspended, suspended.Items[0].ToStatus);
        Assert.Equal("Filter test", suspended.Items[0].Reason);

        Assert.Equal(HttpStatusCode.BadRequest, invalidDates.StatusCode);
    }

    [Fact]
    public async Task Get_ById_Admin_ReturnsDto_UnknownId_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"History detail {Guid.NewGuid():N}";
        var productId = await CreateProductAsync(admin, name, isPublished: false, reason: "Detail");

        var list = await admin.GetFromJsonAsync<PageResult<ListProductStatusHistoriesQueryDto>>(
            $"/ProductStatusHistories?productId={productId}");
        var id = list!.Items[0].Id;

        var dto = await admin.GetFromJsonAsync<GetProductStatusHistoryByIdQueryDto>(
            $"/ProductStatusHistories/{id}");
        var missing = await admin.GetAsync("/ProductStatusHistories/999999");

        Assert.NotNull(dto);
        Assert.Equal(id, dto!.Id);
        Assert.Equal(productId, dto.ProductId);
        Assert.Equal(name, dto.ProductName);
        Assert.Equal("Detail", dto.Reason);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var error = await missing.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("nije pronađen", error!.Message);
    }

    [Fact]
    public async Task Post_Product_ReasonTooLong_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/Products", new
        {
            Name = $"Long reason {Guid.NewGuid():N}",
            PriceBam = 10m,
            IsPublished = false,
            StatusChangeReason = new string('x', ProductStatusHistoryEntity.Constraints.ReasonMaxLength + 1)
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<int> CreateProductAsync(
        HttpClient adminClient,
        string name,
        bool isPublished,
        string? reason = null)
    {
        var response = await adminClient.PostAsJsonAsync("/Products", new
        {
            Name = name,
            PriceBam = 10m,
            IsPublished = isPublished,
            StatusChangeReason = reason
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }
}
