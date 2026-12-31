using Market.Application.Modules.Sales.RefundRequests.Queries.Report;

namespace Market.Application.Abstractions;

/// <summary>
/// Builds PDF bytes for refund request reports.
/// </summary>
public interface IRefundRequestPdfGenerator
{
    byte[] GenerateDetail(RefundRequestDetailReportModel model);

    byte[] GeneratePeriod(RefundRequestPeriodReportModel model);
}
