using Market.Application.Common;
using Market.Application.Modules.Notifications.Queries.List;
using Market.Application.Modules.Notifications.Queries.UnreadCount;
using Market.Domain.Entities.Notifications;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.NotificationTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class NotificationIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public NotificationIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_List_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/Notifications");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnreadCount_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/Notifications/unread-count");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Put_Read_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.PutAsync("/Notifications/1/read", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_AcquisitionRequest_WritesUnreadAdminNotification()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var before = await admin.GetFromJsonAsync<GetUnreadNotificationCountQueryDto>(
            "/Notifications/unread-count");
        var name = $"Notify {Guid.NewGuid():N}";

        var createResponse = await admin.PostAsJsonAsync("/AcquisitionRequests", new
        {
            ProposedProductName = name,
            ProposedLicenseQty = 4,
            EstimatedCostBam = 40m
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        var requestId = created!["id"];

        var after = await admin.GetFromJsonAsync<GetUnreadNotificationCountQueryDto>(
            "/Notifications/unread-count");
        var unread = await admin.GetFromJsonAsync<PageResult<ListNotificationsQueryDto>>(
            "/Notifications?isRead=false&paging.page=1&paging.pageSize=1000");

        Assert.NotNull(before);
        Assert.NotNull(after);
        Assert.Equal(before!.Count + 1, after!.Count);

        Assert.NotNull(unread);
        var row = unread!.Items.First(x => x.RelatedEntityId == requestId);
        Assert.Equal(NotificationType.AcquisitionSubmitted, row.Type);
        Assert.Equal("AcquisitionRequest", row.RelatedEntityType);
        Assert.False(row.IsRead);
        Assert.Contains(name, row.Body);
    }

    [Fact]
    public async Task Put_ReadAndUnread_UpdatesOwnNotification_OtherUser_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");
        var name = $"Read {Guid.NewGuid():N}";

        var createResponse = await admin.PostAsJsonAsync("/AcquisitionRequests", new
        {
            ProposedProductName = name,
            ProposedLicenseQty = 3,
            EstimatedCostBam = 30m
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        var requestId = created!["id"];

        var unread = await admin.GetFromJsonAsync<PageResult<ListNotificationsQueryDto>>(
            "/Notifications?isRead=false&paging.page=1&paging.pageSize=1000");
        var notificationId = unread!.Items.First(x => x.RelatedEntityId == requestId).Id;
        var countBeforeRead = (await admin.GetFromJsonAsync<GetUnreadNotificationCountQueryDto>(
            "/Notifications/unread-count"))!.Count;

        var otherUser = await customer.PutAsync($"/Notifications/{notificationId}/read", null);
        var markRead = await admin.PutAsync($"/Notifications/{notificationId}/read", null);
        var readList = await admin.GetFromJsonAsync<PageResult<ListNotificationsQueryDto>>(
            "/Notifications?isRead=true&paging.page=1&paging.pageSize=1000");
        var countAfterRead = (await admin.GetFromJsonAsync<GetUnreadNotificationCountQueryDto>(
            "/Notifications/unread-count"))!.Count;

        var markUnread = await admin.PutAsync($"/Notifications/{notificationId}/unread", null);
        var unreadAgain = await admin.GetFromJsonAsync<PageResult<ListNotificationsQueryDto>>(
            "/Notifications?isRead=false&paging.page=1&paging.pageSize=1000");
        var missing = await admin.PutAsync("/Notifications/999999/read", null);

        Assert.Equal(HttpStatusCode.NotFound, otherUser.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, markRead.StatusCode);
        Assert.Contains(readList!.Items, x => x.Id == notificationId && x.IsRead && x.ReadAtUtc != null);
        Assert.Equal(countBeforeRead - 1, countAfterRead);

        Assert.Equal(HttpStatusCode.NoContent, markUnread.StatusCode);
        Assert.Contains(unreadAgain!.Items, x => x.Id == notificationId && !x.IsRead && x.ReadAtUtc == null);

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var error = await missing.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("nije pronađena", error!.Message);
    }
}
