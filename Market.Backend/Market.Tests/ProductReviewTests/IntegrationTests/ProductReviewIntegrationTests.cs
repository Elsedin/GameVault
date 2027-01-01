using Market.Application.Common;
using Market.Application.Modules.Catalog.ProductReviews;
using Market.Application.Modules.Catalog.ProductReviews.Queries.Summary;
using Market.Application.Modules.Sales.CartItems.Queries.List;
using Market.Application.Modules.Sales.Orders.Queries.GetById;
using Market.Application.Modules.Sales.Payments.Commands.Start;
using Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;
using Market.Domain.Entities.Sales;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.ProductReviewTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class ProductReviewIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ProductReviewIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Put_Review_PaidCustomer_CreatesReview()
    {
        var customer = await CustomerClientAsync();
        var (_, productId) = await PayForNewProductAsync(customer);

        var response = await customer.PutAsJsonAsync($"/Products/{productId}/reviews", new
        {
            Rating = 5,
            Comment = "Excellent game."
        });
        var review = await response.Content.ReadFromJsonAsync<ProductReviewDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(review);
        Assert.Equal(productId, review.ProductId);
        Assert.Equal(5, review.Rating);
        Assert.Equal("Excellent game.", review.Comment);
        Assert.False(string.IsNullOrWhiteSpace(review.CustomerName));
    }

    [Fact]
    public async Task Put_Review_SameCustomerUpdates_DoesNotCreateSecondRow()
    {
        var customer = await CustomerClientAsync();
        var (_, productId) = await PayForNewProductAsync(customer);

        var first = await PutReviewAsync(customer, productId, 4, "Good.");
        var second = await PutReviewAsync(customer, productId, 2, "Changed my mind.");

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(2, second.Rating);
        Assert.Equal("Changed my mind.", second.Comment);

        var list = await _factory.CreateClient()
            .GetFromJsonAsync<PageResult<ProductReviewDto>>($"/Products/{productId}/reviews?paging.pageSize=50");
        Assert.Equal(1, list!.TotalItems);
        Assert.Equal(second.Id, Assert.Single(list.Items).Id);
    }

    [Fact]
    public async Task Get_ReviewsAndSummary_ReturnPagedListAndAverage()
    {
        var nina = await CustomerClientAsync();
        var iris = await _factory.GetAuthenticatedClientAsync("iris.memic@email.com", "Customer123!");
        var admin = await _factory.GetAuthenticatedClientAsync();
        var productId = await CreatePublishedProductAsync(admin);

        await PayForProductAsync(nina, productId);
        await PayForProductAsync(iris, productId);
        await PutReviewAsync(nina, productId, 5, "Loved it.");
        await PutReviewAsync(iris, productId, 3, "It was fine.");

        var anonymous = _factory.CreateClient();
        var list = await anonymous.GetFromJsonAsync<PageResult<ProductReviewDto>>(
            $"/Products/{productId}/reviews?paging.page=1&paging.pageSize=10");
        var summary = await anonymous.GetFromJsonAsync<ProductRatingSummaryDto>(
            $"/Products/{productId}/reviews/summary");

        Assert.Equal(2, list!.TotalItems);
        Assert.Equal(2, list.Items.Count);
        Assert.Contains(list.Items, x => x.Rating == 5 && x.Comment == "Loved it.");
        Assert.Contains(list.Items, x => x.Rating == 3 && x.Comment == "It was fine.");
        Assert.Equal(2, summary!.ReviewCount);
        Assert.Equal(4.00m, summary.AverageRating);
    }

    [Fact]
    public async Task Put_Review_UnpaidOrder_ReturnsConflict()
    {
        var customer = await CustomerClientAsync();
        var productId = await CreatePublishedProductAsync(await _factory.GetAuthenticatedClientAsync());
        await CheckoutAsync(customer, productId);

        var response = await customer.PutAsJsonAsync($"/Products/{productId}/reviews", new
        {
            Rating = 4,
            Comment = "Not paid yet."
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Put_Review_Guest_ReturnsUnauthorized()
    {
        var productId = await CreatePublishedProductAsync(await _factory.GetAuthenticatedClientAsync());
        var anonymous = _factory.CreateClient();

        var response = await anonymous.PutAsJsonAsync($"/Products/{productId}/reviews", new
        {
            Rating = 4,
            Comment = "Guest review."
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Put_Review_RefundedOrder_ReturnsConflict()
    {
        var customer = await CustomerClientAsync();
        var (orderId, productId) = await PayForNewProductAsync(customer);
        var created = await customer.PostAsJsonAsync("/RefundRequests", new
        {
            OrderId = orderId,
            Reason = "Please refund."
        });
        created.EnsureSuccessStatusCode();
        var refundId = (await created.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
        var admin = await _factory.GetAuthenticatedClientAsync();
        (await admin.PostAsync($"/RefundRequests/{refundId}/approve", null)).EnsureSuccessStatusCode();

        var order = await customer.GetFromJsonAsync<GetOrderByIdQueryDto>($"/Orders/{orderId}");
        Assert.Equal(OrderStatusType.Refunded, order!.Status);

        var response = await customer.PutAsJsonAsync($"/Products/{productId}/reviews", new
        {
            Rating = 1,
            Comment = "Already refunded."
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Put_Review_OtherCustomersPaidOrder_ReturnsConflict()
    {
        var nina = await CustomerClientAsync();
        var iris = await _factory.GetAuthenticatedClientAsync("iris.memic@email.com", "Customer123!");
        var (_, productId) = await PayForNewProductAsync(nina);

        var response = await iris.PutAsJsonAsync($"/Products/{productId}/reviews", new
        {
            Rating = 5,
            Comment = "I did not buy this."
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Put_Review_InvalidRatingOrEmptyComment_ReturnsBadRequest()
    {
        var customer = await CustomerClientAsync();
        var (_, productId) = await PayForNewProductAsync(customer);

        var badRating = await customer.PutAsJsonAsync($"/Products/{productId}/reviews", new
        {
            Rating = 6,
            Comment = "Too high."
        });
        var emptyComment = await customer.PutAsJsonAsync($"/Products/{productId}/reviews", new
        {
            Rating = 4,
            Comment = "   "
        });

        Assert.Equal(HttpStatusCode.BadRequest, badRating.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, emptyComment.StatusCode);
    }

    [Fact]
    public async Task Get_Reviews_Guest_CanReadPublishedProductReviews()
    {
        var customer = await CustomerClientAsync();
        var (_, productId) = await PayForNewProductAsync(customer);
        await PutReviewAsync(customer, productId, 4, "Readable without login.");

        var anonymous = _factory.CreateClient();
        var listResponse = await anonymous.GetAsync($"/Products/{productId}/reviews");
        var summaryResponse = await anonymous.GetAsync($"/Products/{productId}/reviews/summary");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, summaryResponse.StatusCode);
    }

    private Task<HttpClient> CustomerClientAsync()
        => _factory.GetAuthenticatedClientAsync("nina.bijedic@email.com", "Customer123!");

    private static async Task<ProductReviewDto> PutReviewAsync(
        HttpClient customer,
        int productId,
        int rating,
        string comment)
    {
        var response = await customer.PutAsJsonAsync($"/Products/{productId}/reviews", new { Rating = rating, Comment = comment });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProductReviewDto>())!;
    }

    private async Task<(int OrderId, int ProductId)> PayForNewProductAsync(HttpClient customer)
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var productId = await CreatePublishedProductAsync(admin);
        var orderId = await PayForProductAsync(customer, productId);
        return (orderId, productId);
    }

    private async Task<int> PayForProductAsync(HttpClient customer, int productId)
    {
        var orderId = await CheckoutAsync(customer, productId);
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

    private async Task<int> CheckoutAsync(HttpClient customer, int productId)
    {
        var cart = await customer.GetFromJsonAsync<List<ListCartItemsQueryDto>>("/CartItems");
        foreach (var item in cart!)
            (await customer.DeleteAsync($"/CartItems/{item.Id}")).EnsureSuccessStatusCode();

        var addResponse = await customer.PostAsJsonAsync("/CartItems", new { ProductId = productId, Quantity = 1 });
        addResponse.EnsureSuccessStatusCode();

        var orderResponse = await customer.PostAsJsonAsync("/Orders", new { CurrencyCode = "BAM" });
        orderResponse.EnsureSuccessStatusCode();
        return (await orderResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
    }

    private static async Task<int> CreatePublishedProductAsync(HttpClient admin)
    {
        var productResponse = await admin.PostAsJsonAsync("/Products", new
        {
            Name = $"Review test {Guid.NewGuid():N}",
            PriceBam = 15m,
            IsPublished = true
        });
        productResponse.EnsureSuccessStatusCode();
        return (await productResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>())!["id"];
    }
}
