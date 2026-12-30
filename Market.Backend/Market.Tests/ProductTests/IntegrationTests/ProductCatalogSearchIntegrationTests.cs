using Market.Application.Common;
using Market.Application.Modules.Catalog.DeveloperStudios.Queries.List;
using Market.Application.Modules.Catalog.Genres.Queries.List;
using Market.Application.Modules.Catalog.Products.Queries.List;
using Market.Application.Modules.Catalog.Publishers.Queries.List;
using System.Net.Http.Json;

namespace Market.Tests.ProductTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class ProductCatalogSearchIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ProductCatalogSearchIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Products_SearchByName_ReturnsMatchingProduct()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var token = UniqueToken();
        var id = await CreateProductAsync(admin, name: $"Name {token}");

        var list = await SearchAsync($"/Products?search={token}&paging.pageSize=50");

        Assert.Contains(list.Items, x => x.Id == id);
    }

    [Fact]
    public async Task Get_Products_SearchByDescription_ReturnsMatchingProduct()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var token = UniqueToken();
        var id = await CreateProductAsync(
            admin,
            name: $"Desc product {Guid.NewGuid():N}",
            description: $"A hidden catalog phrase {token} for search.");

        var list = await SearchAsync($"/Products?search={token}&paging.pageSize=50");

        Assert.Contains(list.Items, x => x.Id == id);
    }

    [Fact]
    public async Task Get_Products_SearchByGenre_ReturnsMatchingProduct()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var racing = await FindGenreAsync(admin, "Racing");
        var action = await FindGenreAsync(admin, "Action");
        var matchingId = await CreateProductAsync(
            admin,
            name: $"Genre match {Guid.NewGuid():N}",
            genreIds: [racing.Id]);
        var otherId = await CreateProductAsync(
            admin,
            name: $"Genre other {Guid.NewGuid():N}",
            genreIds: [action.Id]);

        var list = await SearchAsync("/Products?search=Racing&paging.pageSize=50");

        Assert.Contains(list.Items, x => x.Id == matchingId);
        Assert.DoesNotContain(list.Items, x => x.Id == otherId);
    }

    [Fact]
    public async Task Get_Products_SearchByPublisher_ReturnsMatchingProduct()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var fromSoftware = await FindPublisherAsync(admin, "FromSoftware");
        var teamCherry = await FindPublisherAsync(admin, "Team Cherry");
        var matchingId = await CreateProductAsync(
            admin,
            name: $"Publisher match {Guid.NewGuid():N}",
            publisherId: fromSoftware.Id);
        var otherId = await CreateProductAsync(
            admin,
            name: $"Publisher other {Guid.NewGuid():N}",
            publisherId: teamCherry.Id);

        var list = await SearchAsync("/Products?search=FromSoftware&paging.pageSize=50");

        Assert.Contains(list.Items, x => x.Id == matchingId);
        Assert.DoesNotContain(list.Items, x => x.Id == otherId);
    }

    [Fact]
    public async Task Get_Products_SearchByDeveloperStudio_ReturnsMatchingProduct()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var cdProjekt = await FindStudioAsync(admin, "CD PROJEKT RED");
        var teamCherry = await FindStudioAsync(admin, "Team Cherry");
        var matchingId = await CreateProductAsync(
            admin,
            name: $"Studio match {Guid.NewGuid():N}",
            developerStudioId: cdProjekt.Id);
        var otherId = await CreateProductAsync(
            admin,
            name: $"Studio other {Guid.NewGuid():N}",
            developerStudioId: teamCherry.Id);

        var list = await SearchAsync("/Products?search=PROJEKT&paging.pageSize=50");

        Assert.Contains(list.Items, x => x.Id == matchingId);
        Assert.DoesNotContain(list.Items, x => x.Id == otherId);
    }

    [Fact]
    public async Task Get_Products_UnknownSearch_ReturnsEmpty()
    {
        var list = await SearchAsync($"/Products?search={UniqueToken()}&paging.pageSize=50");

        Assert.Empty(list.Items);
        Assert.Equal(0, list.TotalItems);
    }

    [Fact]
    public async Task Get_Products_UnpublishedMatch_IsHiddenFromAnonymous()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var anonymous = _factory.CreateClient();
        var token = UniqueToken();
        var id = await CreateProductAsync(
            admin,
            name: $"Unpublished {Guid.NewGuid():N}",
            description: $"Draft-only description {token}",
            isPublished: false);

        var adminList = await admin.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(
            $"/Products?search={token}&paging.pageSize=50");
        var anonymousList = await anonymous.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(
            $"/Products?search={token}&paging.pageSize=50");

        Assert.Contains(adminList!.Items, x => x.Id == id);
        Assert.DoesNotContain(anonymousList!.Items, x => x.Id == id);
    }

    [Fact]
    public async Task Get_Products_SearchAndGenreId_ReturnsIntersection()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var racing = await FindGenreAsync(admin, "Racing");
        var action = await FindGenreAsync(admin, "Action");
        var token = UniqueToken();
        var matchingId = await CreateProductAsync(
            admin,
            name: $"Both {token}",
            genreIds: [racing.Id]);
        var otherGenreId = await CreateProductAsync(
            admin,
            name: $"Wrong genre {token}",
            genreIds: [action.Id]);

        var list = await SearchAsync(
            $"/Products?search={token}&genreId={racing.Id}&paging.pageSize=50");

        Assert.Contains(list.Items, x => x.Id == matchingId);
        Assert.DoesNotContain(list.Items, x => x.Id == otherGenreId);
    }

    [Fact]
    public async Task Get_Products_WithoutSearch_StillReturnsPagedList()
    {
        var client = _factory.CreateClient();

        var list = await client.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(
            "/Products?paging.page=1&paging.pageSize=10");

        Assert.NotNull(list);
        Assert.True(list.TotalItems >= list.Items.Count);
        Assert.True(list.Items.Count > 0);
        Assert.All(list.Items, x => Assert.True(x.IsPublished));
    }

    private static string UniqueToken() => $"fts{Guid.NewGuid():N}";

    private async Task<PageResult<ListProductsQueryDto>> SearchAsync(string url)
    {
        var client = _factory.CreateClient();
        var list = await client.GetFromJsonAsync<PageResult<ListProductsQueryDto>>(url);
        Assert.NotNull(list);
        return list;
    }

    private static async Task<int> CreateProductAsync(
        HttpClient adminClient,
        string name,
        string? description = null,
        bool isPublished = true,
        int? publisherId = null,
        int? developerStudioId = null,
        int[]? genreIds = null)
    {
        var response = await adminClient.PostAsJsonAsync("/Products", new
        {
            Name = name,
            Description = description,
            PriceBam = 10m,
            IsPublished = isPublished,
            PublisherId = publisherId,
            DeveloperStudioId = developerStudioId,
            GenreIds = genreIds ?? []
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }

    private static async Task<ListGenresQueryDto> FindGenreAsync(HttpClient admin, string name)
    {
        var genres = await admin.GetFromJsonAsync<List<ListGenresQueryDto>>("/Genres");
        return Assert.Single(genres!, g => g.Name == name);
    }

    private static async Task<ListPublishersQueryDto> FindPublisherAsync(HttpClient admin, string name)
    {
        var publishers = await admin.GetFromJsonAsync<List<ListPublishersQueryDto>>("/Publishers");
        return Assert.Single(publishers!, p => p.Name == name);
    }

    private static async Task<ListDeveloperStudiosQueryDto> FindStudioAsync(HttpClient admin, string name)
    {
        var studios = await admin.GetFromJsonAsync<List<ListDeveloperStudiosQueryDto>>("/DeveloperStudios");
        return Assert.Single(studios!, s => s.Name == name);
    }
}
