namespace Market.Application.Modules.Sales.RefundRequests.Queries.Report;

public sealed class RefundRequestReportFileDto
{
    public required byte[] Content { get; init; }

    public required string FileName { get; init; }

    public string ContentType { get; init; } = "application/pdf";
}
