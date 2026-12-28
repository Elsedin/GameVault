using Market.Application.Common;
using Market.Application.Modules.Sales.Orders.Queries.GetById;
using Market.Application.Modules.Sales.Orders.Queries.List;
using Market.Domain.Entities.Sales;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.OrderTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class OrderIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public OrderIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// Creates a product as admin (in the first enabled seeded category) and returns its id.
    /// </summary>
    private static async Task<int> CreateProductAsync(HttpClient adminClient, decimal price, bool isEnabled = true)
    {
        var response = await adminClient.PostAsJsonAsync("/Products", new
        {
            Name = $"Order test {Guid.NewGuid():N}",
            PriceBam = price,
            IsPublished = isEnabled
        });
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return result!["id"];
    }

    /// <summary>
    /// Puts 2 × <paramref name="productId"/> in the cart, checks out and returns the order and its item id.
    /// </summary>
    private static async Task<(int OrderId, int ItemId)> CreateOrderAsync(HttpClient client, int productId)
    {
        var addResponse = await client.PostAsJsonAsync("/CartItems", new { ProductId = productId, Quantity = 2 });
        addResponse.EnsureSuccessStatusCode();

        var response = await client.PostAsJsonAsync("/Orders", new { });
        response.EnsureSuccessStatusCode();

        var orderId = (await response.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
        var order = await client.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        return (orderId, Assert.Single(order!.Items).Id);
    }

    [Fact]
    public async Task Put_Order_ExistingItemGetsAnotherProduct_UsesPriceOfTheNewProduct()
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var firstProductId = await CreateProductAsync(admin, price: 10m);
        var secondProductId = await CreateProductAsync(admin, price: 25m);
        var (orderId, itemId) = await CreateOrderAsync(admin, firstProductId);

        // Act: the same item (Id), another product
        var response = await admin.PutAsJsonAsync($"/Orders/{orderId}", new
        {
            Items = new[] { new { Id = itemId, ProductId = secondProductId, Quantity = 2 } }
        });
        var order = await admin.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");

        // Assert: 2 × 25 = 50
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var item = Assert.Single(order!.Items);
        Assert.Equal(itemId, item.Id);
        Assert.Equal(secondProductId, item.Product.ProductId);
        Assert.Equal(25m, item.UnitPrice);
        Assert.Equal(50m, item.LineTotal);
        Assert.Equal(50m, order.TotalAmount);

        // Ticket 126: address and city of the user who placed the order (seeded admin)
        Assert.Equal("Maršala Tita 1", order.User.UserAddress);
        Assert.Equal("Sarajevo", order.User.UserCity);
    }

    [Fact]
    public async Task Put_Order_ExistingItemGetsDisabledProduct_ShouldReturnConflict()
    {
        // Arrange
        var admin = await _factory.GetAuthenticatedClientAsync();
        var enabledProductId = await CreateProductAsync(admin, price: 10m);
        var disabledProductId = await CreateProductAsync(admin, price: 10m, isEnabled: false);
        var (orderId, itemId) = await CreateOrderAsync(admin, enabledProductId);

        // Act
        var response = await admin.PutAsJsonAsync($"/Orders/{orderId}", new
        {
            Items = new[] { new { Id = itemId, ProductId = disabledProductId, Quantity = 1 } }
        });

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Get_List_Admin_SortsByColumn_AndKeepsStatusFilter()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var cheapProductId = await CreateProductAsync(admin, price: 10m);
        var midProductId = await CreateProductAsync(admin, price: 20m);
        var expensiveProductId = await CreateProductAsync(admin, price: 30m);

        var cheap = await CreateOrderAsync(admin, cheapProductId);
        var mid = await CreateOrderAsync(admin, midProductId);
        var expensive = await CreateOrderAsync(admin, expensiveProductId);
        var ids = new[] { cheap.OrderId, mid.OrderId, expensive.OrderId };

        var asc = await admin.GetFromJsonAsync<PageResult<ListOrdersQueryDto>>(
            "/Orders?status=1&sortBy=totalAmount&sortDesc=false&paging.page=1&paging.pageSize=200");
        var desc = await admin.GetFromJsonAsync<PageResult<ListOrdersQueryDto>>(
            "/Orders?status=1&sortBy=totalAmount&sortDesc=true&paging.page=1&paging.pageSize=200");
        var invalid = await admin.GetAsync("/Orders?sortBy=unknownColumn");

        Assert.NotNull(asc);
        Assert.Equal(
            [20m, 40m, 60m],
            asc!.Items.Where(x => ids.Contains(x.Id)).Select(x => x.TotalAmount).ToArray());
        Assert.All(asc.Items, x => Assert.Equal(OrderStatusType.Draft, x.Status));

        Assert.NotNull(desc);
        Assert.Equal(
            [60m, 40m, 20m],
            desc!.Items.Where(x => ids.Contains(x.Id)).Select(x => x.TotalAmount).ToArray());

        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }
}
