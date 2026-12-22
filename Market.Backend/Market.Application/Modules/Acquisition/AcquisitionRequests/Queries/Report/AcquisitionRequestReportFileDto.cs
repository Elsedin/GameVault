namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Report;

public sealed class AcquisitionRequestReportFileDto
{
    public required byte[] Content { get; init; }

    public required string FileName { get; init; }

    public string ContentType { get; init; } = "application/pdf";
}
