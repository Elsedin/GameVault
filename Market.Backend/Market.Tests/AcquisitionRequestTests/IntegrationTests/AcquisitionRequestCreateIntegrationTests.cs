using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;
using Market.Domain.Entities.Acquisition;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace Market.Tests.AcquisitionRequestTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class AcquisitionRequestCreateIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public AcquisitionRequestCreateIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_Create_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.PostAsJsonAsync("/AcquisitionRequests", ValidBody("Anon game"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_Create_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.PostAsJsonAsync("/AcquisitionRequests", ValidBody("Customer game"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_Create_InvalidName_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/AcquisitionRequests", new
        {
            ProposedProductName = "",
            ProposedLicenseQty = 10,
            EstimatedCostBam = 50m
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_Create_Admin_CreatesDraft_AndGetByIdReturnsIt()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"Create {Guid.NewGuid():N}";

        var createResponse = await admin.PostAsJsonAsync("/AcquisitionRequests", new
        {
            ProposedProductName = name,
            Description = "Need licenses for catalog.",
            ProposedLicenseQty = 12,
            EstimatedCostBam = 240m,
            Items = new[]
            {
                new { Title = name, Quantity = 12, EstimatedUnitCostBam = 20m }
            }
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        var id = created!["id"];

        var dto = await admin.GetFromJsonAsync<GetAcquisitionRequestByIdQueryDto>(
            $"/AcquisitionRequests/{id}");

        Assert.NotNull(dto);
        Assert.Equal(id, dto!.Id);
        Assert.Equal(name, dto.ProposedProductName);
        Assert.Equal(AcquisitionRequestStatus.Draft, dto.Status);
        Assert.StartsWith("AR-", dto.RequestNumber);
        Assert.Equal(12, dto.ProposedLicenseQty);
        Assert.Single(dto.Items);
        Assert.Equal(240m, dto.Items[0].LineEstimatedCostBam);
    }

    [Fact]
    public async Task Post_Create_UnknownPublisher_ReturnsNotFound()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.PostAsJsonAsync("/AcquisitionRequests", new
        {
            ProposedProductName = $"Missing publisher {Guid.NewGuid():N}",
            ProposedLicenseQty = 5,
            EstimatedCostBam = 10m,
            PublisherId = 999999
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Contains("nije pronađen", error!.Message);
    }

    private static object ValidBody(string name) => new
    {
        ProposedProductName = name,
        ProposedLicenseQty = 5,
        EstimatedCostBam = 25m
    };
}
