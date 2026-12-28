using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Application.Modules.Sales.Orders.Queries.GetById;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.OrderTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class CheckoutFromCartIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CheckoutFromCartIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Checkout_OrdersActiveCartItems_AndClearsActiveCart()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        await EmptyActiveCartAsync(customer);
        var firstProductId = await CreateProductAsync(admin, price: 10m);
        var secondProductId = await CreateProductAsync(admin, price: 7.5m);
        await AddCartItemAsync(customer, firstProductId, quantity: 2);
        await AddCartItemAsync(customer, secondProductId, quantity: 4);

        var response = await customer.PostAsJsonAsync("/Orders", new { Note = "Checkout test" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var orderId = (await response.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        Assert.Equal(2, order!.Items.Count);
        Assert.Contains(order.Items, x => x.Product.ProductId == firstProductId && x.Quantity == 2 && x.LineTotal == 20m);
        Assert.Contains(order.Items, x => x.Product.ProductId == secondProductId && x.Quantity == 4 && x.LineTotal == 30m);
        Assert.Equal(50m, order.TotalAmount);
        Assert.Equal("Checkout test", order.Note);

        var cart = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        Assert.Empty(cart!);
    }

    [Fact]
    public async Task Checkout_SavedForLaterItem_IsNotOrdered_AndStaysSaved()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        await EmptyActiveCartAsync(customer);
        var orderedProductId = await CreateProductAsync(admin, price: 12m);
        var savedProductId = await CreateProductAsync(admin, price: 30m);
        await AddCartItemAsync(customer, orderedProductId, quantity: 1);
        var savedId = await AddCartItemAsync(customer, savedProductId, quantity: 1);
        var saveResponse = await customer.PutAsync($"/CartItems/{savedId}/save-for-later", null);
        saveResponse.EnsureSuccessStatusCode();

        var response = await customer.PostAsJsonAsync("/Orders", new { });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var orderId = (await response.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        var item = Assert.Single(order!.Items);
        Assert.Equal(orderedProductId, item.Product.ProductId);
        Assert.Equal(12m, order.TotalAmount);

        var saved = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems/saved");
        Assert.Contains(saved!, x => x.Id == savedId && x.ProductId == savedProductId);

        await customer.DeleteAsync($"/CartItems/{savedId}");
    }

    [Fact]
    public async Task Checkout_EmptyCart_ReturnsConflict()
    {
        var customer = await CustomerClientAsync();
        await EmptyActiveCartAsync(customer);

        var response = await customer.PostAsJsonAsync("/Orders", new { });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Checkout_UnpublishedProductInCart_ReturnsConflict_AndKeepsCart()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await CustomerClientAsync();
        await EmptyActiveCartAsync(customer);
        var productName = $"Checkout test {Guid.NewGuid():N}";
        var createResponse = await admin.PostAsJsonAsync("/Products", new
        {
            Name = productName,
            PriceBam = 10m,
            IsPublished = true
        });
        createResponse.EnsureSuccessStatusCode();
        var productId = (await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
        var cartItemId = await AddCartItemAsync(customer, productId, quantity: 1);

        var unpublish = await admin.PutAsJsonAsync($"/Products/{productId}", new
        {
            Name = productName,
            PriceBam = 10m,
            IsPublished = false
        });
        unpublish.EnsureSuccessStatusCode();

        var response = await customer.PostAsJsonAsync("/Orders", new { });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var cart = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        Assert.Contains(cart!, x => x.Id == cartItemId);

        await customer.DeleteAsync($"/CartItems/{cartItemId}");
    }

    private Task<HttpClient> CustomerClientAsync()
    {
        return _factory.GetAuthenticatedClientAsync("nina.bijedic@email.com", "Customer123!");
    }

    private static async Task EmptyActiveCartAsync(HttpClient customer)
    {
        var cart = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        foreach (var item in cart!)
        {
            var response = await customer.DeleteAsync($"/CartItems/{item.Id}");
            response.EnsureSuccessStatusCode();
        }
    }

    private static async Task<int> CreateProductAsync(HttpClient adminClient, decimal price)
    {
        var response = await adminClient.PostAsJsonAsync("/Products", new
        {
            Name = $"Checkout test {Guid.NewGuid():N}",
            PriceBam = price,
            IsPublished = true
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }

    private static async Task<int> AddCartItemAsync(HttpClient customer, int productId, int quantity)
    {
        var response = await customer.PostAsJsonAsync("/CartItems", new
        {
            ProductId = productId,
            Quantity = quantity
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }
}
