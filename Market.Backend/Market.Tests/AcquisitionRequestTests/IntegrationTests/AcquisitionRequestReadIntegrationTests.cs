using Market.Application.Common;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;
using Market.Domain.Entities.Acquisition;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.AcquisitionRequestTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class AcquisitionRequestReadIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public AcquisitionRequestReadIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_List_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/AcquisitionRequests");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_List_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.GetAsync("/AcquisitionRequests");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_List_Admin_FiltersBySearchAndStatus_AndPages()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var token = Guid.NewGuid().ToString("N")[..8];
        await SeedRequestsAsync(
            ($"AR-{token}-A", $"Alpha {token}", AcquisitionRequestStatus.Draft),
            ($"AR-{token}-B", $"Beta {token}", AcquisitionRequestStatus.Pending),
            ($"AR-{token}-C", $"Gamma {token}", AcquisitionRequestStatus.Draft));

        var search = await admin.GetFromJsonAsync<PageResult<ListAcquisitionRequestsQueryDto>>(
            $"/AcquisitionRequests?search={token}&paging.page=1&paging.pageSize=2");
        var pending = await admin.GetFromJsonAsync<PageResult<ListAcquisitionRequestsQueryDto>>(
            $"/AcquisitionRequests?search={token}&status={(int)AcquisitionRequestStatus.Pending}");

        Assert.NotNull(search);
        Assert.Equal(3, search!.TotalItems);
        Assert.Equal(2, search.Items.Count);
        Assert.All(search.Items, x => Assert.Contains(token, x.ProposedProductName));

        Assert.NotNull(pending);
        Assert.Single(pending!.Items);
        Assert.Equal(AcquisitionRequestStatus.Pending, pending.Items[0].Status);
        Assert.Equal($"Beta {token}", pending.Items[0].ProposedProductName);
    }

    [Fact]
    public async Task Get_List_Admin_SortsByColumn_AndKeepsSearchFilter()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var token = Guid.NewGuid().ToString("N")[..8];
        await SeedRequestsAsync(
            ($"AR-{token}-C", $"Gamma {token}", AcquisitionRequestStatus.Draft),
            ($"AR-{token}-A", $"Alpha {token}", AcquisitionRequestStatus.Draft),
            ($"AR-{token}-B", $"Beta {token}", AcquisitionRequestStatus.Pending));

        var asc = await admin.GetFromJsonAsync<PageResult<ListAcquisitionRequestsQueryDto>>(
            $"/AcquisitionRequests?search={token}&sortBy=proposedProductName&sortDesc=false");
        var desc = await admin.GetFromJsonAsync<PageResult<ListAcquisitionRequestsQueryDto>>(
            $"/AcquisitionRequests?search={token}&sortBy=proposedProductName&sortDesc=true");
        var invalid = await admin.GetAsync("/AcquisitionRequests?sortBy=unknownColumn");

        Assert.NotNull(asc);
        Assert.Equal(
            [$"Alpha {token}", $"Beta {token}", $"Gamma {token}"],
            asc!.Items.Select(x => x.ProposedProductName).ToArray());

        Assert.NotNull(desc);
        Assert.Equal(
            [$"Gamma {token}", $"Beta {token}", $"Alpha {token}"],
            desc!.Items.Select(x => x.ProposedProductName).ToArray());

        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    [Fact]
    public async Task Get_ById_Admin_ReturnsDtoWithItems_UnknownId_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var token = Guid.NewGuid().ToString("N")[..8];
        var id = await SeedRequestWithItemAsync($"AR-{token}", $"Detail {token}");

        var dto = await admin.GetFromJsonAsync<GetAcquisitionRequestByIdQueryDto>(
            $"/AcquisitionRequests/{id}");
        var missing = await admin.GetAsync("/AcquisitionRequests/999999");

        Assert.NotNull(dto);
        Assert.Equal(id, dto!.Id);
        Assert.Equal($"AR-{token}", dto.RequestNumber);
        Assert.Equal($"Detail {token}", dto.ProposedProductName);
        Assert.Single(dto.Items);
        Assert.Equal($"Detail {token}", dto.Items[0].Title);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        var error = await missing.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("nije pronađen", error!.Message);
    }

    private async Task SeedRequestsAsync(
        params (string Number, string Name, AcquisitionRequestStatus Status)[] rows)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var adminId = await db.Users
            .Where(u => u.Email == CustomWebApplicationFactory<Program>.AdminEmail)
            .Select(u => u.Id)
            .SingleAsync();

        var now = DateTime.UtcNow;
        foreach (var row in rows)
        {
            db.AcquisitionRequests.Add(new AcquisitionRequestEntity
            {
                RequestNumber = row.Number,
                CreatedByUserId = adminId,
                ProposedProductName = row.Name,
                ProposedLicenseQty = 10,
                EstimatedCostBam = 100m,
                Status = row.Status,
                CreatedAtUtc = now
            });
        }

        await db.SaveChangesAsync();
    }

    private async Task<int> SeedRequestWithItemAsync(string number, string name)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var adminId = await db.Users
            .Where(u => u.Email == CustomWebApplicationFactory<Program>.AdminEmail)
            .Select(u => u.Id)
            .SingleAsync();

        var request = new AcquisitionRequestEntity
        {
            RequestNumber = number,
            CreatedByUserId = adminId,
            ProposedProductName = name,
            ProposedLicenseQty = 5,
            EstimatedCostBam = 50m,
            Status = AcquisitionRequestStatus.Draft,
            CreatedAtUtc = DateTime.UtcNow,
            Items =
            {
                new AcquisitionRequestItemEntity
                {
                    Title = name,
                    Quantity = 5,
                    EstimatedUnitCostBam = 10m,
                    LineEstimatedCostBam = 50m,
                    CreatedAtUtc = DateTime.UtcNow
                }
            }
        };

        db.AcquisitionRequests.Add(request);
        await db.SaveChangesAsync();
        return request.Id;
    }
}
