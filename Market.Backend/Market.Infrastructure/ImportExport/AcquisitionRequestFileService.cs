using ClosedXML.Excel;
using Market.Application.Abstractions;
using Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Market.Infrastructure.ImportExport;

public sealed class AcquisitionRequestFileService : IAcquisitionRequestFileService
{
    private static readonly string[] ExportHeaders =
    [
        "RequestNumber",
        "ProposedProductName",
        "SupplierName",
        "ProposedLicenseQty",
        "EstimatedCostBam",
        "Status",
        "CreatedAtUtc"
    ];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public byte[] WriteExport(string format, IReadOnlyList<AcquisitionRequestExportRow> rows)
    {
        return AcquisitionRequestFileFormats.Normalize(format) switch
        {
            AcquisitionRequestFileFormats.Csv => WriteCsv(rows),
            AcquisitionRequestFileFormats.Xlsx => WriteXlsx(rows),
            AcquisitionRequestFileFormats.Json => WriteJson(rows),
            _ => throw new InvalidOperationException($"Unsupported export format '{format}'.")
        };
    }

    public IReadOnlyList<AcquisitionRequestImportRow> ReadImport(string format, byte[] content)
    {
        return AcquisitionRequestFileFormats.Normalize(format) switch
        {
            AcquisitionRequestFileFormats.Csv => ReadCsv(content),
            AcquisitionRequestFileFormats.Xlsx => ReadXlsx(content),
            AcquisitionRequestFileFormats.Json => ReadJson(content),
            _ => throw new InvalidOperationException($"Unsupported import format '{format}'.")
        };
    }

    private static byte[] WriteCsv(IReadOnlyList<AcquisitionRequestExportRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(',', ExportHeaders.Select(EscapeCsv)));

        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(',',
            [
                EscapeCsv(row.RequestNumber),
                EscapeCsv(row.ProposedProductName),
                EscapeCsv(row.SupplierName),
                EscapeCsv(row.ProposedLicenseQty.ToString(CultureInfo.InvariantCulture)),
                EscapeCsv(row.EstimatedCostBam.ToString(CultureInfo.InvariantCulture)),
                EscapeCsv(row.Status),
                EscapeCsv(row.CreatedAtUtc.ToString("O", CultureInfo.InvariantCulture))
            ]));
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    private static byte[] WriteXlsx(IReadOnlyList<AcquisitionRequestExportRow> rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet("AcquisitionRequests");

        for (var i = 0; i < ExportHeaders.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = ExportHeaders[i];
        }

        for (var r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var excelRow = r + 2;
            sheet.Cell(excelRow, 1).Value = row.RequestNumber;
            sheet.Cell(excelRow, 2).Value = row.ProposedProductName;
            sheet.Cell(excelRow, 3).Value = row.SupplierName ?? string.Empty;
            sheet.Cell(excelRow, 4).Value = row.ProposedLicenseQty;
            sheet.Cell(excelRow, 5).Value = row.EstimatedCostBam;
            sheet.Cell(excelRow, 6).Value = row.Status;
            sheet.Cell(excelRow, 7).Value = row.CreatedAtUtc;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static byte[] WriteJson(IReadOnlyList<AcquisitionRequestExportRow> rows)
    {
        return JsonSerializer.SerializeToUtf8Bytes(rows, JsonOptions);
    }

    private static IReadOnlyList<AcquisitionRequestImportRow> ReadCsv(byte[] content)
    {
        var text = Encoding.UTF8.GetString(StripBom(content));
        var lines = ParseCsv(text);
        if (lines.Count == 0)
        {
            return [];
        }

        var headers = lines[0];
        var rows = new List<AcquisitionRequestImportRow>();
        for (var i = 1; i < lines.Count; i++)
        {
            if (lines[i].All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            rows.Add(ToImportRow(i + 1, headers, lines[i]));
        }

        return rows;
    }

    private static IReadOnlyList<AcquisitionRequestImportRow> ReadXlsx(byte[] content)
    {
        using var stream = new MemoryStream(content);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheets.First();
        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        if (lastRow == 0)
        {
            return [];
        }

        var lastCol = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
        var headers = new List<string>();
        for (var c = 1; c <= lastCol; c++)
        {
            headers.Add(sheet.Cell(1, c).GetString());
        }

        var rows = new List<AcquisitionRequestImportRow>();
        for (var r = 2; r <= lastRow; r++)
        {
            var values = new List<string>();
            var empty = true;
            for (var c = 1; c <= lastCol; c++)
            {
                var value = sheet.Cell(r, c).GetFormattedString();
                values.Add(value);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    empty = false;
                }
            }

            if (empty)
            {
                continue;
            }

            rows.Add(ToImportRow(r, headers, values));
        }

        return rows;
    }

    private static IReadOnlyList<AcquisitionRequestImportRow> ReadJson(byte[] content)
    {
        var items = JsonSerializer.Deserialize<List<JsonImportItem>>(StripBom(content), JsonOptions) ?? [];
        var rows = new List<AcquisitionRequestImportRow>();
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            rows.Add(new AcquisitionRequestImportRow
            {
                RowNumber = i + 1,
                ProposedProductName = item.ProposedProductName,
                SupplierName = item.SupplierName,
                ProposedLicenseQty = item.ProposedLicenseQty?.ToString(CultureInfo.InvariantCulture),
                EstimatedCostBam = item.EstimatedCostBam?.ToString(CultureInfo.InvariantCulture)
            });
        }

        return rows;
    }

    private static AcquisitionRequestImportRow ToImportRow(
        int rowNumber,
        IReadOnlyList<string> headers,
        IReadOnlyList<string> values)
    {
        return new AcquisitionRequestImportRow
        {
            RowNumber = rowNumber,
            ProposedProductName = GetValue(headers, values, "ProposedProductName", "ProductName"),
            SupplierName = GetValue(headers, values, "SupplierName", "Supplier"),
            ProposedLicenseQty = GetValue(headers, values, "ProposedLicenseQty", "LicenseQty"),
            EstimatedCostBam = GetValue(headers, values, "EstimatedCostBam", "EstimatedCost")
        };
    }

    private static string? GetValue(
        IReadOnlyList<string> headers,
        IReadOnlyList<string> values,
        params string[] names)
    {
        for (var i = 0; i < headers.Count; i++)
        {
            if (names.Any(name => string.Equals(headers[i].Trim(), name, StringComparison.OrdinalIgnoreCase)))
            {
                return i < values.Count ? values[i] : null;
            }
        }

        return null;
    }

    private static string EscapeCsv(string? value)
    {
        var text = value ?? string.Empty;
        if (text.Contains('"') || text.Contains(',') || text.Contains('\n') || text.Contains('\r'))
        {
            return $"\"{text.Replace("\"", "\"\"")}\"";
        }

        return text;
    }

    private static List<List<string>> ParseCsv(string text)
    {
        var rows = new List<List<string>>();
        var current = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(c);
                }

                continue;
            }

            switch (c)
            {
                case '"':
                    inQuotes = true;
                    break;
                case ',':
                    current.Add(field.ToString());
                    field.Clear();
                    break;
                case '\r':
                    break;
                case '\n':
                    current.Add(field.ToString());
                    field.Clear();
                    rows.Add(current);
                    current = [];
                    break;
                default:
                    field.Append(c);
                    break;
            }
        }

        if (inQuotes || field.Length > 0 || current.Count > 0)
        {
            current.Add(field.ToString());
            rows.Add(current);
        }

        return rows;
    }

    private static byte[] StripBom(byte[] content)
    {
        if (content.Length >= 3 && content[0] == 0xEF && content[1] == 0xBB && content[2] == 0xBF)
        {
            return content[3..];
        }

        return content;
    }

    private sealed class JsonImportItem
    {
        public string? ProposedProductName { get; set; }

        public string? SupplierName { get; set; }

        public decimal? ProposedLicenseQty { get; set; }

        public decimal? EstimatedCostBam { get; set; }
    }
}
