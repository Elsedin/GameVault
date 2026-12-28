using Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Create;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Delete;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Import;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Update;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Export;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Report;
using Market.Shared.Constants;

namespace Market.API.Controllers;

/// <summary>
/// Acquisition requests (admin). Create, update, delete, list, details, PDF report, import and export.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Admin)]
public class AcquisitionRequestsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateAcquisitionRequestCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateAcquisitionRequestCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteAcquisitionRequestCommand { Id = id }, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetAcquisitionRequestByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var dto = await sender.Send(new GetAcquisitionRequestByIdQuery { Id = id }, ct);
        return dto;
    }

    [HttpGet("report")]
    public async Task<IActionResult> Report(
        [FromQuery] GetAcquisitionRequestReportQuery query,
        CancellationToken ct)
    {
        var file = await sender.Send(query, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export(
        [FromQuery] ExportAcquisitionRequestsQuery query,
        CancellationToken ct)
    {
        var file = await sender.Send(query, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Imports draft requests from csv, xlsx or json. Multipart field name: <c>file</c>.
    /// Invalid rows are skipped; the response lists imported count and row errors.
    /// </summary>
    [HttpPost("import")]
    [RequestSizeLimit(ImportAcquisitionRequestsCommand.MaxRequestSizeBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ImportAcquisitionRequestsCommand.MaxRequestSizeBytes)]
    public async Task<ImportAcquisitionRequestsCommandDto> Import(IFormFile? file, CancellationToken ct)
    {
        var command = new ImportAcquisitionRequestsCommand
        {
            Content = file is null ? [] : await ReadAllBytesAsync(file, ct),
            FileName = file?.FileName ?? string.Empty
        };

        return await sender.Send(command, ct);
    }

    [HttpGet]
    public async Task<PageResult<ListAcquisitionRequestsQueryDto>> List(
        [FromQuery] ListAcquisitionRequestsQuery query,
        CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    private static async Task<byte[]> ReadAllBytesAsync(IFormFile file, CancellationToken ct)
    {
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer, ct);
        return buffer.ToArray();
    }
}
