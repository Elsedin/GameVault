namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Import;

/// <summary>
/// Imports draft acquisition requests from a CSV, Excel or JSON file.
/// The controller copies IFormFile into bytes so Application stays free of ASP.NET types.
/// </summary>
public sealed class ImportAcquisitionRequestsCommand : IRequest<ImportAcquisitionRequestsCommandDto>
{
    public const int MaxFileSizeBytes = 2 * 1024 * 1024;

    public const int MaxRequestSizeBytes = MaxFileSizeBytes + 64 * 1024;

    public byte[] Content { get; init; } = [];

    public string FileName { get; init; } = string.Empty;
}
