using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Queries.Report;

public sealed class RefundRequestDetailReportModel
{
    public required int Id { get; init; }
    public required int OrderId { get; init; }
    public required string? OrderNumber { get; init; }
    public required string? UserEmail { get; init; }
    public required int PaymentTransactionId { get; init; }
    public required string Reason { get; init; }
    public required RefundRequestStatus Status { get; init; }
    public required string RefundCurrencyCode { get; init; }
    public required decimal RefundAmount { get; init; }
    public required decimal ExchangeRateUsed { get; init; }
    public required string? ProviderRefundId { get; init; }
    public required string? ReviewComment { get; init; }
    public required DateTime RequestedAtUtc { get; init; }
    public required DateTime? ReviewedAtUtc { get; init; }
    public required DateTime? CompletedAtUtc { get; init; }
    public required DateTime GeneratedAtUtc { get; init; }
}

public sealed class RefundRequestPeriodReportModel
{
    public required DateOnly DateFrom { get; init; }
    public required DateOnly DateTo { get; init; }
    public required DateTime GeneratedAtUtc { get; init; }
    public required IReadOnlyList<RefundRequestPeriodReportRowModel> Rows { get; init; }
}

public sealed class RefundRequestPeriodReportRowModel
{
    public required int Id { get; init; }
    public required string? OrderNumber { get; init; }
    public required string? UserEmail { get; init; }
    public required RefundRequestStatus Status { get; init; }
    public required string RefundCurrencyCode { get; init; }
    public required decimal RefundAmount { get; init; }
    public required decimal ExchangeRateUsed { get; init; }
    public required DateTime RequestedAtUtc { get; init; }
}
