using Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Export;

public sealed class ExportAcquisitionRequestsQuery : IRequest<AcquisitionRequestExportFileDto>
{
    /// <summary>csv, xlsx or json.</summary>
    public string? Format { get; init; }

    /// <summary>Search by request number or proposed product name (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only requests in this status. (optional)</summary>
    public AcquisitionRequestStatus? Status { get; init; }
}
