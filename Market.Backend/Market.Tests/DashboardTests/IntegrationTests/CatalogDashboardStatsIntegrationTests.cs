using Market.Application.Modules.Dashboard.Queries.GetCatalogStats;
using Market.Domain.Entities.Acquisition;
using Market.Domain.Entities.Catalog;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.DashboardTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class CatalogDashboardStatsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CatalogDashboardStatsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_CatalogStats_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/Dashboard/catalog-stats");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_CatalogStats_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.GetAsync("/Dashboard/catalog-stats");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_CatalogStats_Admin_ReturnsCountsByStatus()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var stats = await admin.GetFromJsonAsync<GetCatalogDashboardStatsQueryDto>(
            "/Dashboard/catalog-stats");

        Assert.NotNull(stats);
        Assert.Equal(
            Enum.GetValues<AcquisitionRequestStatus>().Length,
            stats.AcquisitionRequestsByStatus.Count);
        Assert.Equal(
            Enum.GetValues<ProductStatus>().Length,
            stats.ProductsByStatus.Count);
        Assert.All(stats.AcquisitionRequestsByStatus, x => Assert.True(x.Count >= 0));
        Assert.All(stats.ProductsByStatus, x => Assert.True(x.Count >= 0));
        Assert.Contains(stats.ProductsByStatus, x => x.Status == ProductStatus.Published && x.Count > 0);
    }

    [Fact]
    public async Task Get_CatalogStats_DeletedProduct_IsExcluded()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var before = await GetStatsAsync(admin);
        var draftBefore = Count(before.ProductsByStatus, ProductStatus.Draft);

        var productId = await CreateDraftProductAsync(admin, $"Dashboard product {Guid.NewGuid():N}");
        var afterCreate = await GetStatsAsync(admin);
        Assert.Equal(draftBefore + 1, Count(afterCreate.ProductsByStatus, ProductStatus.Draft));

        var deleteResponse = await admin.DeleteAsync($"/Products/{productId}");
        deleteResponse.EnsureSuccessStatusCode();

        var afterDelete = await GetStatsAsync(admin);
        Assert.Equal(draftBefore, Count(afterDelete.ProductsByStatus, ProductStatus.Draft));
    }

    [Fact]
    public async Task Get_CatalogStats_DeletedAcquisitionRequest_IsExcluded()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var before = await GetStatsAsync(admin);
        var draftBefore = Count(before.AcquisitionRequestsByStatus, AcquisitionRequestStatus.Draft);

        var requestId = await CreateDraftRequestAsync(admin, $"Dashboard request {Guid.NewGuid():N}");
        var afterCreate = await GetStatsAsync(admin);
        Assert.Equal(draftBefore + 1, Count(afterCreate.AcquisitionRequestsByStatus, AcquisitionRequestStatus.Draft));

        var deleteResponse = await admin.DeleteAsync($"/AcquisitionRequests/{requestId}");
        deleteResponse.EnsureSuccessStatusCode();

        var afterDelete = await GetStatsAsync(admin);
        Assert.Equal(draftBefore, Count(afterDelete.AcquisitionRequestsByStatus, AcquisitionRequestStatus.Draft));
    }

    private static async Task<GetCatalogDashboardStatsQueryDto> GetStatsAsync(HttpClient admin)
    {
        var stats = await admin.GetFromJsonAsync<GetCatalogDashboardStatsQueryDto>(
            "/Dashboard/catalog-stats");
        Assert.NotNull(stats);
        return stats;
    }

    private static int Count(
        IReadOnlyList<ProductStatusCountDto> rows,
        ProductStatus status)
    {
        return Assert.Single(rows, x => x.Status == status).Count;
    }

    private static int Count(
        IReadOnlyList<AcquisitionRequestStatusCountDto> rows,
        AcquisitionRequestStatus status)
    {
        return Assert.Single(rows, x => x.Status == status).Count;
    }

    private static async Task<int> CreateDraftProductAsync(HttpClient admin, string name)
    {
        var response = await admin.PostAsJsonAsync("/Products", new
        {
            Name = name,
            PriceBam = 10m,
            IsPublished = false
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }

    private static async Task<int> CreateDraftRequestAsync(HttpClient admin, string name)
    {
        var response = await admin.PostAsJsonAsync("/AcquisitionRequests", new
        {
            ProposedProductName = name,
            ProposedLicenseQty = 5,
            EstimatedCostBam = 25m
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }
}
