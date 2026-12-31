using Market.Application.Abstractions;
using Market.Application.Modules.Sales.RefundRequests.Queries.Report;
using Market.Domain.Entities.Sales;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace Market.Infrastructure.Reports;

public sealed class RefundRequestPdfGenerator : IRefundRequestPdfGenerator
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("en-GB");

    public byte[] GenerateDetail(RefundRequestDetailReportModel model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                ConfigurePage(page);
                page.Header().Element(h => ComposeHeader(h, "Refund request report", model.GeneratedAtUtc));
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

                        AddInfoRow(table, "Refund request ID", model.Id.ToString(Culture));
                        AddInfoRow(table, "Order", Display(model.OrderNumber) + $" (#{model.OrderId})");
                        AddInfoRow(table, "Customer", Display(model.UserEmail));
                        AddInfoRow(table, "Payment transaction ID", model.PaymentTransactionId.ToString(Culture));
                        AddInfoRow(table, "Status", FormatStatus(model.Status));
                        AddInfoRow(table, "Refund amount", FormatAmount(model.RefundAmount, model.RefundCurrencyCode));
                        AddInfoRow(table, "Currency", model.RefundCurrencyCode);
                        AddInfoRow(table, "Exchange rate", FormatRate(model.ExchangeRateUsed));
                        AddInfoRow(table, "Reason", model.Reason);
                        AddInfoRow(table, "Provider refund id", Display(model.ProviderRefundId));
                        AddInfoRow(table, "Review comment", Display(model.ReviewComment));
                        AddInfoRow(table, "Requested", FormatDateTime(model.RequestedAtUtc));
                        AddInfoRow(table, "Reviewed", FormatDateTime(model.ReviewedAtUtc));
                        AddInfoRow(table, "Completed", FormatDateTime(model.CompletedAtUtc));
                    });
                });
            });
        }).GeneratePdf();
    }

    public byte[] GeneratePeriod(RefundRequestPeriodReportModel model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                ConfigurePage(page, landscape: true);
                page.Header().Element(h => ComposeHeader(h, "Refund requests report", model.GeneratedAtUtc));
                page.Content().Column(column =>
                {
                    column.Spacing(10);
                    column.Item().Text(
                            $"Parameters: start date = {model.DateFrom:dd.MM.yyyy}, end date = {model.DateTo:dd.MM.yyyy}")
                        .FontSize(10)
                        .FontColor(Colors.Grey.Darken2);

                    if (model.Rows.Count == 0)
                    {
                        column.Item().Text("No refund requests in this period.").Italic();
                    }
                    else
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("ID");
                                header.Cell().Element(HeaderCell).Text("Order");
                                header.Cell().Element(HeaderCell).Text("Customer");
                                header.Cell().Element(HeaderCell).Text("Status");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Amount");
                                header.Cell().Element(HeaderCell).Text("Currency");
                                header.Cell().Element(HeaderCell).AlignRight().Text("Rate");
                                header.Cell().Element(HeaderCell).Text("Requested");
                            });

                            foreach (var row in model.Rows)
                            {
                                table.Cell().Element(BodyCell).Text(row.Id.ToString(Culture));
                                table.Cell().Element(BodyCell).Text(Display(row.OrderNumber));
                                table.Cell().Element(BodyCell).Text(Display(row.UserEmail));
                                table.Cell().Element(BodyCell).Text(FormatStatus(row.Status));
                                table.Cell().Element(BodyCell).AlignRight().Text(row.RefundAmount.ToString("N2", Culture));
                                table.Cell().Element(BodyCell).Text(row.RefundCurrencyCode);
                                table.Cell().Element(BodyCell).AlignRight().Text(FormatRate(row.ExchangeRateUsed));
                                table.Cell().Element(BodyCell).Text(FormatDate(row.RequestedAtUtc));
                            }
                        });

                        column.Item().AlignRight().Text($"Refund requests: {model.Rows.Count}").Bold();
                    }
                });
            });
        }).GeneratePdf();
    }

    private static void ConfigurePage(PageDescriptor page, bool landscape = false)
    {
        page.Size(landscape ? PageSizes.A4.Landscape() : PageSizes.A4);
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

    private static string FormatAmount(decimal value, string currency) =>
        $"{value.ToString("N2", Culture)} {currency}";

    private static string FormatRate(decimal value) =>
        value.ToString("0.######", Culture);

    private static string FormatDate(DateTime value) =>
        value.ToString("dd.MM.yyyy", Culture);

    private static string FormatDateTime(DateTime? value) =>
        value is null ? "–" : value.Value.ToString("dd.MM.yyyy HH:mm", Culture) + " UTC";

    private static string FormatStatus(RefundRequestStatus status) => status switch
    {
        RefundRequestStatus.Pending => "Pending",
        RefundRequestStatus.Approved => "Approved",
        RefundRequestStatus.Rejected => "Rejected",
        RefundRequestStatus.Completed => "Completed",
        _ => status.ToString()
    };
}
