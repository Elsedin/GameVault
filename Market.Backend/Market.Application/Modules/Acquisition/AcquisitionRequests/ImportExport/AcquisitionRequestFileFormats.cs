namespace Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

public static class AcquisitionRequestFileFormats
{
    public const string Csv = "csv";
    public const string Xlsx = "xlsx";
    public const string Json = "json";

    public static readonly string[] All = [Csv, Xlsx, Json];

    public static bool IsSupported(string? format)
    {
        return All.Contains(Normalize(format), StringComparer.OrdinalIgnoreCase);
    }

    public static string Normalize(string? format)
    {
        return (format ?? string.Empty).Trim().TrimStart('.').ToLowerInvariant();
    }

    public static string? FromFileName(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        var extension = Path.GetExtension(fileName);
        var format = Normalize(extension);
        return IsSupported(format) ? format : null;
    }

    public static string ContentType(string format) => Normalize(format) switch
    {
        Csv => "text/csv",
        Xlsx => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        Json => "application/json",
        _ => "application/octet-stream"
    };
}
