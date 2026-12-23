namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.Report;

public sealed class PaymentTransactionReportFileDto
{
    public required byte[] Content { get; init; }

    public required string FileName { get; init; }

    public string ContentType { get; init; } = "application/pdf";
}
