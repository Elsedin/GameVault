using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Report;

namespace Market.Application.Abstractions;

/// <summary>
/// Builds PDF bytes for acquisition request reports.
/// </summary>
public interface IAcquisitionRequestPdfGenerator
{
    byte[] GenerateDetail(AcquisitionRequestDetailReportModel model);

    byte[] GeneratePeriod(AcquisitionRequestPeriodReportModel model);
}
