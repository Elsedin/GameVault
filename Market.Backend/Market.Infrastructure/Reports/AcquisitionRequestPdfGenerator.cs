using Market.Application.Abstractions;
using Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Report;
using Market.Domain.Entities.Acquisition;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Market.Infrastructure.Reports;

public sealed class AcquisitionRequestPdfGenerator : IAcquisitionRequestPdfGenerator
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("en-GB");

    public byte[] GenerateDetail(AcquisitionRequestDetailReportModel model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                ConfigurePage(page);
                page.Header().Element(h => ComposeHeader(h, "Acquisition request report", model.GeneratedAtUtc));
                page.Content().Column(column =>
                {
                    column.Spacing(10);
                    column.Item().Text($"Parameters: ID = {model.Id}").FontSize(10).FontColor(Colors.Grey.Darken2);

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                        });

                        AddInfoRow(table, "Request number", model.RequestNumber);
                        AddInfoRow(table, "Product", model.ProposedProductName);
                        AddInfoRow(table, "Supplier", Display(model.SupplierName));
                        AddInfoRow(table, "Publisher", Display(model.PublisherName));
                        AddInfoRow(table, "Developer studio", Display(model.DeveloperStudioName));
                        AddInfoRow(table, "Release date", FormatDate(model.ReleaseDate));
                        AddInfoRow(table, "Status", FormatStatus(model.Status));
                        AddInfoRow(table, "Licenses", model.ProposedLicenseQty.ToString(Culture));
                        AddInfoRow(table, "Estimated cost", FormatMoney(model.EstimatedCostBam));
                        AddInfoRow(table, "Created", FormatDateTime(model.CreatedAtUtc));
                        AddInfoRow(table, "Submitted", FormatDateTime(model.SubmittedAtUtc));
                        AddInfoRow(table, "Description", Display(model.Description));
                    });

                    column.Item().PaddingTop(8).Text("Items").Bold().FontSize(12);

                    if (model.Items.Count == 0)
                    {
                        column.Item().Text("No items on this request.").Italic();
                    }
                    else
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("Title");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Qty");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Unit cost");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Line cost");
                            });

                            foreach (var item in model.Items)
                            {
                                table.Cell().Element(BodyCell).Text(item.Title);
                                table.Cell().Element(BodyCell).AlignRight().Text(item.Quantity.ToString(Culture));
                                table.Cell().Element(BodyCell).AlignRight().Text(FormatMoney(item.EstimatedUnitCostBam));
                                table.Cell().Element(BodyCell).AlignRight().Text(FormatMoney(item.LineEstimatedCostBam));
                            }
                        });
                    }
                });
            });
        }).GeneratePdf();
    }

    public byte[] GeneratePeriod(AcquisitionRequestPeriodReportModel model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                ConfigurePage(page);
                page.Header().Element(h => ComposeHeader(h, "Acquisition requests report", model.GeneratedAtUtc));
                page.Content().Column(column =>
                {
                    column.Spacing(10);
                    column.Item().Text(
                            $"Parameters: start date = {model.DateFrom:dd.MM.yyyy}, end date = {model.DateTo:dd.MM.yyyy}")
                        .FontSize(10)
                        .FontColor(Colors.Grey.Darken2);

                    if (model.Rows.Count == 0)
                    {
                        column.Item().Text("No acquisition requests in this period.").Italic();
                    }
                    else
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("Number");
                                header.Cell().Element(HeaderCell).Text("Product");
                                header.Cell().Element(HeaderCell).Text("Supplier");
                                header.Cell().Element(HeaderCell).Text("Status");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Licenses");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Cost");
                                header.Cell().Element(HeaderCell).Text("Created");
                            });

                            foreach (var row in model.Rows)
                            {
                                table.Cell().Element(BodyCell).Text(row.RequestNumber);
                                table.Cell().Element(BodyCell).Text(row.ProposedProductName);
                                table.Cell().Element(BodyCell).Text(Display(row.SupplierName));
                                table.Cell().Element(BodyCell).Text(FormatStatus(row.Status));
                                table.Cell().Element(BodyCell).AlignRight().Text(row.ProposedLicenseQty.ToString(Culture));
                                table.Cell().Element(BodyCell).AlignRight().Text(FormatMoney(row.EstimatedCostBam));
                                table.Cell().Element(BodyCell).Text(FormatDate(row.CreatedAtUtc));
                            }
                        });

                        var total = model.Rows.Sum(x => x.EstimatedCostBam);
                        column.Item().AlignRight().Text(
                                $"Requests: {model.Rows.Count}    Total estimated cost: {FormatMoney(total)}")
                            .Bold();
                    }
                });
            });
        }).GeneratePdf();
    }

    private static void ConfigurePage(PageDescriptor page)
    {
        page.Size(PageSizes.A4);
        page.Margin(30);
        page.DefaultTextStyle(x => x.FontSize(10));
        page.Footer().AlignCenter().Text(text =>
        {
            text.Span("Page ");
            text.CurrentPageNumber();
            text.Span(" / ");
            text.TotalPages();
        });
    }

    private static void ComposeHeader(IContainer container, string title, DateTime generatedAtUtc)
    {
        container.Column(column =>
        {
            column.Item().Text("GameVault").Bold().FontSize(16).FontColor(Colors.Blue.Darken2);
            column.Item().Text(title).FontSize(13);
            column.Item().Text($"Generated: {FormatDateTime(generatedAtUtc)}").FontSize(9).FontColor(Colors.Grey.Darken1);
            column.Item().PaddingBottom(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
        });
    }

    private static void AddInfoRow(TableDescriptor table, string label, string value)
    {
        table.Cell().Element(BodyCell).Text(label).SemiBold();
        table.Cell().Element(BodyCell).Text(value);
    }

    private static IContainer HeaderCell(IContainer container) =>
        container.Background(Colors.Grey.Lighten3).Padding(4).DefaultTextStyle(x => x.SemiBold());

    private static IContainer BodyCell(IContainer container) =>
        container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4);

    private static string Display(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "–" : value;

    private static string FormatMoney(decimal value) =>
        $"{value.ToString("N2", Culture)} BAM";

    private static string FormatDate(DateTime? value) =>
        value is null ? "–" : value.Value.ToString("dd.MM.yyyy", Culture);

    private static string FormatDateTime(DateTime? value) =>
        value is null ? "–" : value.Value.ToString("dd.MM.yyyy HH:mm", Culture) + " UTC";

    private static string FormatStatus(AcquisitionRequestStatus status) => status switch
    {
        AcquisitionRequestStatus.Draft => "Draft",
        AcquisitionRequestStatus.Pending => "Pending",
        AcquisitionRequestStatus.Approved => "Approved",
        AcquisitionRequestStatus.Rejected => "Rejected",
        AcquisitionRequestStatus.ReturnedForEdit => "Returned for edit",
        AcquisitionRequestStatus.Completed => "Completed",
        _ => status.ToString()
    };
}
