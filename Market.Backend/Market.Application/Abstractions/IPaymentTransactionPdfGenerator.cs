using Market.Application.Modules.Sales.PaymentTransactions.Queries.Report;

namespace Market.Application.Abstractions;

/// <summary>
/// Builds PDF bytes for payment transaction reports.
/// </summary>
public interface IPaymentTransactionPdfGenerator
{
    byte[] GenerateDetail(PaymentTransactionDetailReportModel model);

    byte[] GeneratePeriod(PaymentTransactionPeriodReportModel model);
}
