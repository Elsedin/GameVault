using Market.Domain.Entities.Acquisition;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Market.Tests.AcquisitionRequestTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class AcquisitionRequestReportIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public AcquisitionRequestReportIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Report_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/AcquisitionRequests/report?id=1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.GetAsync("/AcquisitionRequests/report?id=1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_MissingParams_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync("/AcquisitionRequests/report");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_DateFromAfterDateTo_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync(
            "/AcquisitionRequests/report?dateFrom=2026-12-22&dateTo=2026-12-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Report_UnknownId_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync("/AcquisitionRequests/report?id=999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("nije pronađen", error!.Message);
    }

    [Fact]
    public async Task Get_Report_ById_Admin_ReturnsPdf()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var token = Guid.NewGuid().ToString("N")[..8];
        var id = await SeedRequestWithItemAsync($"AR-{token}", $"Pdf {token}");

        var response = await admin.GetAsync($"/AcquisitionRequests/report?id={id}");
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
        var token = Guid.NewGuid().ToString("N")[..8];
        await SeedRequestWithItemAsync($"AR-{token}", $"Period {token}", DateTime.UtcNow);

        var from = DateTime.UtcNow.Date.AddDays(-1).ToString("yyyy-MM-dd");
        var to = DateTime.UtcNow.Date.AddDays(1).ToString("yyyy-MM-dd");
        var response = await admin.GetAsync($"/AcquisitionRequests/report?dateFrom={from}&dateTo={to}");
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
            "/AcquisitionRequests/report?dateFrom=2000-01-01&dateTo=2000-01-02");
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(bytes, 0, 4));
    }

    private async Task<int> SeedRequestWithItemAsync(
        string number,
        string name,
        DateTime? createdAtUtc = null)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var adminId = await db.Users
            .Where(u => u.Email == CustomWebApplicationFactory<Program>.AdminEmail)
            .Select(u => u.Id)
            .SingleAsync();

        var created = createdAtUtc ?? DateTime.UtcNow;
        var request = new AcquisitionRequestEntity
        {
            RequestNumber = number,
            CreatedByUserId = adminId,
            ProposedProductName = name,
            ProposedLicenseQty = 5,
            EstimatedCostBam = 50m,
            Status = AcquisitionRequestStatus.Draft,
            CreatedAtUtc = created,
            Items =
            {
                new AcquisitionRequestItemEntity
                {
                    Title = name,
                    Quantity = 5,
                    EstimatedUnitCostBam = 10m,
                    LineEstimatedCostBam = 50m,
                    CreatedAtUtc = created
                }
            }
        };

        db.AcquisitionRequests.Add(request);
        await db.SaveChangesAsync();
        return request.Id;
    }
}
