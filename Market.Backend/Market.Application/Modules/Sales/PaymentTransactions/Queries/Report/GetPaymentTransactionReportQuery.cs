namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.Report;

public sealed class GetPaymentTransactionReportQuery : IRequest<PaymentTransactionReportFileDto>
{
    /// <summary>When set, the report is for this one transaction (dates are ignored).</summary>
    public int? Id { get; init; }

    /// <summary>Inclusive start date (UTC calendar day). Required when Id is not set.</summary>
    public DateOnly? DateFrom { get; init; }

    /// <summary>Inclusive end date (UTC calendar day). Required when Id is not set.</summary>
    public DateOnly? DateTo { get; init; }
}
