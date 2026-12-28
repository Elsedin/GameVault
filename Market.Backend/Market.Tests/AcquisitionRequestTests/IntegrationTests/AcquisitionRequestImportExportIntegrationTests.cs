using Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Import;
using Market.Domain.Entities.Acquisition;
using Market.Shared.Dtos;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Market.Tests.AcquisitionRequestTests.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class AcquisitionRequestImportExportIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public AcquisitionRequestImportExportIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Export_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.GetAsync("/AcquisitionRequests/export?format=csv");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_Import_Anonymous_ReturnsUnauthorized()
    {
        var anonymous = _factory.CreateClient();

        var response = await anonymous.PostAsync("/AcquisitionRequests/import", CsvForm(ValidCsv("Anon")));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_Export_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.GetAsync("/AcquisitionRequests/export?format=json");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_Import_Customer_ReturnsForbidden()
    {
        var customer = await _factory.GetAuthenticatedClientAsync(
            "nina.bijedic@email.com", "Customer123!");

        var response = await customer.PostAsync("/AcquisitionRequests/import", CsvForm(ValidCsv("Customer")));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Export_InvalidFormat_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();

        var response = await admin.GetAsync("/AcquisitionRequests/export?format=pdf");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("csv", "text/csv")]
    [InlineData("xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [InlineData("json", "application/json")]
    public async Task Get_Export_Admin_ReturnsFile(string format, string contentType)
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var token = Guid.NewGuid().ToString("N")[..8];
        var name = $"Export {token}";
        await CreateRequestAsync(admin, name);

        var response = await admin.GetAsync($"/AcquisitionRequests/export?format={format}&search={Uri.EscapeDataString(name)}");
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(contentType, response.Content.Headers.ContentType?.MediaType);
        Assert.True(bytes.Length > 0);

        if (format == "csv")
        {
            var text = Encoding.UTF8.GetString(bytes);
            Assert.Contains("ProposedProductName", text);
            Assert.Contains(name, text);
        }
        else if (format == "json")
        {
            using var doc = JsonDocument.Parse(bytes);
            Assert.Equal(JsonValueKind.Array, doc.RootElement.ValueKind);
            Assert.Contains(doc.RootElement.EnumerateArray(), x => x.GetProperty("proposedProductName").GetString() == name);
        }
        else
        {
            Assert.Equal("PK", Encoding.ASCII.GetString(bytes, 0, 2));
        }
    }

    [Fact]
    public async Task Get_Export_StatusFilter_OmitsOtherStatuses()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var token = Guid.NewGuid().ToString("N")[..8];
        var draftName = $"Draft {token}";
        await CreateRequestAsync(admin, draftName);

        var response = await admin.GetAsync(
            $"/AcquisitionRequests/export?format=json&status=Pending&search={Uri.EscapeDataString(token)}");
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain(json.EnumerateArray(), x => x.GetProperty("proposedProductName").GetString() == draftName);
    }

    [Theory]
    [InlineData("csv")]
    [InlineData("xlsx")]
    [InlineData("json")]
    public async Task Post_Import_ValidFile_CreatesDraft(string format)
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"Import {format} {Guid.NewGuid():N}";

        var file = format switch
        {
            "csv" => CsvForm(ValidCsv(name), "requests.csv"),
            "json" => JsonForm(name),
            _ => XlsxForm(name)
        };

        var response = await admin.PostAsync("/AcquisitionRequests/import", file);
        var result = await response.Content.ReadFromJsonAsync<ImportAcquisitionRequestsCommandDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(1, result!.ImportedCount);
        Assert.Equal(0, result.SkippedCount);

        var list = await admin.GetFromJsonAsync<JsonElement>(
            $"/AcquisitionRequests?search={Uri.EscapeDataString(name)}&paging.page=1&paging.pageSize=10");
        var items = list.GetProperty("items").EnumerateArray()
            .Where(x => x.GetProperty("proposedProductName").GetString() == name)
            .ToList();
        Assert.NotEmpty(items);
        Assert.All(items, item =>
            Assert.Equal((int)AcquisitionRequestStatus.Draft, item.GetProperty("status").GetInt32()));
    }

    [Fact]
    public async Task Post_Import_MixedRows_ImportsValidAndReturnsErrors()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var good = $"Good {Guid.NewGuid():N}";
        var csv = "ProposedProductName,SupplierName,ProposedLicenseQty,EstimatedCostBam\n" +
                  $"{good},,4,40\n" +
                  ",,0,-1\n";

        var response = await admin.PostAsync("/AcquisitionRequests/import", CsvForm(csv));
        var result = await response.Content.ReadFromJsonAsync<ImportAcquisitionRequestsCommandDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(1, result!.ImportedCount);
        Assert.Equal(1, result.SkippedCount);
        Assert.Single(result.Errors);
        Assert.Contains("Naziv igre", result.Errors[0].Message);

        var list = await admin.GetFromJsonAsync<JsonElement>(
            $"/AcquisitionRequests?search={Uri.EscapeDataString(good)}&paging.page=1&paging.pageSize=10");
        Assert.Equal(1, list.GetProperty("totalItems").GetInt32());
    }

    [Fact]
    public async Task Post_Import_UnknownSupplier_SkipsRow()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        var name = $"Supplier miss {Guid.NewGuid():N}";
        var csv = "ProposedProductName,SupplierName,ProposedLicenseQty,EstimatedCostBam\n" +
                  $"{name},No Such Supplier,3,15\n";

        var response = await admin.PostAsync("/AcquisitionRequests/import", CsvForm(csv));
        var result = await response.Content.ReadFromJsonAsync<ImportAcquisitionRequestsCommandDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, result!.ImportedCount);
        Assert.Equal(1, result.SkippedCount);
        Assert.Contains("Dobavljač", result.Errors[0].Message);
    }

    [Fact]
    public async Task Post_Import_MissingFile_ReturnsBadRequest()
    {
        var admin = await _factory.GetAuthenticatedClientAsync();
        using var form = new MultipartFormDataContent();

        var response = await admin.PostAsync("/AcquisitionRequests/import", form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.NotNull(error);
    }

    private static async Task CreateRequestAsync(HttpClient admin, string name)
    {
        var response = await admin.PostAsJsonAsync("/AcquisitionRequests", new
        {
            ProposedProductName = name,
            ProposedLicenseQty = 5,
            EstimatedCostBam = 25m
        });
        response.EnsureSuccessStatusCode();
    }

    private static string ValidCsv(string name) =>
        "ProposedProductName,SupplierName,ProposedLicenseQty,EstimatedCostBam\n" +
        $"{name},,6,30\n";

    private static MultipartFormDataContent CsvForm(string csv, string fileName = "requests.csv")
    {
        var form = new MultipartFormDataContent();
        var content = new ByteArrayContent(Encoding.UTF8.GetBytes(csv));
        content.Headers.ContentType = new MediaTypeHeaderValue("text/csv");
        form.Add(content, "file", fileName);
        return form;
    }

    private static MultipartFormDataContent JsonForm(string name)
    {
        var json = $$"""[{"proposedProductName":"{{name}}","proposedLicenseQty":6,"estimatedCostBam":30}]""";
        var form = new MultipartFormDataContent();
        var content = new ByteArrayContent(Encoding.UTF8.GetBytes(json));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        form.Add(content, "file", "requests.json");
        return form;
    }

    private static MultipartFormDataContent XlsxForm(string name)
    {
        using var workbook = new ClosedXML.Excel.XLWorkbook();
        var sheet = workbook.AddWorksheet("AcquisitionRequests");
        sheet.Cell(1, 1).Value = "ProposedProductName";
        sheet.Cell(1, 2).Value = "SupplierName";
        sheet.Cell(1, 3).Value = "ProposedLicenseQty";
        sheet.Cell(1, 4).Value = "EstimatedCostBam";
        sheet.Cell(2, 1).Value = name;
        sheet.Cell(2, 3).Value = 6;
        sheet.Cell(2, 4).Value = 30;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        var form = new MultipartFormDataContent();
        var content = new ByteArrayContent(stream.ToArray());
        content.Headers.ContentType = new MediaTypeHeaderValue(
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        form.Add(content, "file", "requests.xlsx");
        return form;
    }
}
