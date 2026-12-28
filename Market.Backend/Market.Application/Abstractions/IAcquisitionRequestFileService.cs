using Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

namespace Market.Application.Abstractions;

/// <summary>
/// Reads and writes acquisition request import/export files (CSV, Excel, JSON).
/// </summary>
public interface IAcquisitionRequestFileService
{
    byte[] WriteExport(string format, IReadOnlyList<AcquisitionRequestExportRow> rows);

    IReadOnlyList<AcquisitionRequestImportRow> ReadImport(string format, byte[] content);
}
