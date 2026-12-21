using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;
using Market.Domain.Entities.Acquisition;
using Market.Shared.Dtos;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.AcquisitionRequestTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class AcquisitionRequestUpdateDeleteIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public AcquisitionRequestUpdateDeleteIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Put_Update_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.PutAsJsonAsync("/AcquisitionRequests/1", ValidBody("Anon"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Put_Update_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.PutAsJsonAsync("/AcquisitionRequests/1", ValidBody("Customer"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Put_Update_Admin_UpdatesDraft_AndReplacesItems()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateDraftAsync(admin, $"Update {Guid.NewGuid():N}");
        var newName = $"Updated {Guid.NewGuid():N}";

        var updateResponse = await admin.PutAsJsonAsync($"/AcquisitionRequests/{id}", new
        {
            ProposedProductName = newName,
            Description = "Updated draft.",
            ProposedLicenseQty = 8,
            EstimatedCostBam = 80m,
            Items = new[]
            {
                new { Title = newName, Quantity = 8, EstimatedUnitCostBam = 10m }
            }
        });

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var dto = await admin.GetFromJsonAsync<GetAcquisitionRequestByIdQueryDto>(
            $"/AcquisitionRequests/{id}");

        Assert.NotNull(dto);
        Assert.Equal(newName, dto!.ProposedProductName);
        Assert.Equal(8, dto.ProposedLicenseQty);
        Assert.Equal(AcquisitionRequestStatus.Draft, dto.Status);
        Assert.Single(dto.Items);
        Assert.Equal(80m, dto.Items[0].LineEstimatedCostBam);
    }

    [Fact]
    public async Task Put_Update_InvalidName_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateDraftAsync(admin, $"Invalid {Guid.NewGuid():N}");

        var response = await admin.PutAsJsonAsync($"/AcquisitionRequests/{id}", new
        {
            ProposedProductName = "",
            ProposedLicenseQty = 5,
            EstimatedCostBam = 10m
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Put_And_Delete_NonDraft_ReturnConflict()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateDraftAsync(admin, $"Pending {Guid.NewGuid():N}");
        await SetStatusAsync(id, AcquisitionRequestStatus.Pending);

        var update = await admin.PutAsJsonAsync($"/AcquisitionRequests/{id}", ValidBody("Nope"));
        var delete = await admin.DeleteAsync($"/AcquisitionRequests/{id}");

        Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
    }

    [Fact]
    public async Task Delete_Admin_DeletesDraft_ThenGetById_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var id = await CreateDraftAsync(admin, $"Delete {Guid.NewGuid():N}");

        var deleteResponse = await admin.DeleteAsync($"/AcquisitionRequests/{id}");
        var getResponse = await admin.GetAsync($"/AcquisitionRequests/{id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.DeleteAsync("/AcquisitionRequests/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("nije pronađen", error!.Message);
    }

    private static async Task<int> CreateDraftAsync(HttpClient admin, string name)
    {
        var response = await admin.PostAsJsonAsync("/AcquisitionRequests", ValidBody(name));
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        return created!["id"];
    }

    private async Task SetStatusAsync(int id, AcquisitionRequestStatus status)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var entity = await db.AcquisitionRequests.SingleAsync(x => x.Id == id);
        entity.Status = status;
        await db.SaveChangesAsync();
    }

    private static object ValidBody(string name) => new
    {
        ProposedProductName = name,
        ProposedLicenseQty = 5,
        EstimatedCostBam = 25m
    };
}
