using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.CartItemTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class CartItemIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CartItemIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_List_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();
        var response = await anonymous.GetAsync("/CartItems");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanAddUpdateAndDeleteOwnCartItem()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        var productId = await CreateProductAsync(admin, price: 12.5m);

        var addResponse = await customer.PostAsJsonAsync("/CartItems", new
        {
            ProductId = productId,
            Quantity = 2
        });
        Assert.Equal(HttpStatusCode.Created, addResponse.StatusCode);
        var created = await addResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        var id = created!["id"];

        var list = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        var item = Assert.Single(list!, x => x.Id == id);
        Assert.Equal(productId, item.ProductId);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(12.5m, item.Price);
        Assert.Equal(25m, item.LineTotal);

        var addAgain = await customer.PostAsJsonAsync("/CartItems", new
        {
            ProductId = productId,
            Quantity = 1
        });
        Assert.Equal(HttpStatusCode.Created, addAgain.StatusCode);

        var afterAdd = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        Assert.Equal(3, Assert.Single(afterAdd!, x => x.Id == id).Quantity);

        var updateResponse = await customer.PutAsJsonAsync($"/CartItems/{id}", new { Quantity = 4 });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var afterUpdate = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        Assert.Equal(4, Assert.Single(afterUpdate!, x => x.Id == id).Quantity);

        var deleteResponse = await customer.DeleteAsync($"/CartItems/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var afterDelete = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        Assert.DoesNotContain(afterDelete!, x => x.Id == id);
    }

    [Fact]
    public async Task Post_UnpublishedProduct_ReturnsConflict()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        var productId = await CreateProductAsync(admin, price: 10m, isPublished: false);

        var response = await customer.PostAsJsonAsync("/CartItems", new
        {
            ProductId = productId,
            Quantity = 1
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Post_UnknownProduct_ReturnsNotFound()
    {
        var customer = await CustomerClientAsync();
        var response = await customer.PostAsJsonAsync("/CartItems", new
        {
            ProductId = 999999,
            Quantity = 1
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_InvalidQuantity_ReturnsFieldError()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        var productId = await CreateProductAsync(admin, price: 10m);

        var response = await customer.PostAsJsonAsync("/CartItems", new
        {
            ProductId = productId,
            Quantity = 0
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains(error!.Errors!, e => e.Field == "quantity");
    }

    [Fact]
    public async Task OtherUser_CannotSeeOrChangeCartItem()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        var productId = await CreateProductAsync(admin, price: 10m);

        var addResponse = await customer.PostAsJsonAsync("/CartItems", new
        {
            ProductId = productId,
            Quantity = 1
        });
        addResponse.EnsureSuccessStatusCode();
        var id = (await addResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];

        var adminList = await admin.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        Assert.DoesNotContain(adminList!, x => x.Id == id);

        var updateResponse = await admin.PutAsJsonAsync($"/CartItems/{id}", new { Quantity = 3 });
        Assert.Equal(HttpStatusCode.NotFound, updateResponse.StatusCode);

        var deleteResponse = await admin.DeleteAsync($"/CartItems/{id}");
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);

        var customerList = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        Assert.Contains(customerList!, x => x.Id == id && x.Quantity == 1);

        await customer.DeleteAsync($"/CartItems/{id}");
    }

    private Task<HttpClient> CustomerClientAsync()
    {
        return _factory.GetAuthenticatedClientAsync("nina.bijedic@email.com", "Customer123!");
    }

    private static async Task<int> CreateProductAsync(
        HttpClient adminClient,
        decimal price,
        bool isPublished = true)
    {
        var response = await adminClient.PostAsJsonAsync("/Products", new
        {
            Name = $"Cart test {Guid.NewGuid():N}",
            PriceBam = price,
            IsPublished = isPublished
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }
}
