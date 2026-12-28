namespace Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

public sealed class AcquisitionRequestExportFileDto
{
    public required byte[] Content { get; init; }

    public required string FileName { get; init; }

    public required string ContentType { get; init; }
}
