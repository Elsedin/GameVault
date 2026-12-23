using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.Report;

public sealed class PaymentTransactionDetailReportModel
{
    public required int Id { get; init; }
    public required string? OrderNumber { get; init; }
    public required int OrderId { get; init; }
    public required string? UserEmail { get; init; }
    public required string Provider { get; init; }
    public required string? ProviderPaymentId { get; init; }
    public required PaymentTransactionStatus Status { get; init; }
    public required string CurrencyCode { get; init; }
    public required decimal Amount { get; init; }
    public required decimal ExchangeRateUsed { get; init; }
    public required decimal AmountBam { get; init; }
    public required string? FailureReason { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required DateTime? CompletedAtUtc { get; init; }
    public required DateTime GeneratedAtUtc { get; init; }
}

public sealed class PaymentTransactionPeriodReportModel
{
    public required DateOnly DateFrom { get; init; }
    public required DateOnly DateTo { get; init; }
    public required DateTime GeneratedAtUtc { get; init; }
    public required IReadOnlyList<PaymentTransactionPeriodReportRowModel> Rows { get; init; }
}

public sealed class PaymentTransactionPeriodReportRowModel
{
    public required int Id { get; init; }
    public required string? OrderNumber { get; init; }
    public required string? UserEmail { get; init; }
    public required PaymentTransactionStatus Status { get; init; }
    public required string CurrencyCode { get; init; }
    public required decimal Amount { get; init; }
    public required decimal ExchangeRateUsed { get; init; }
    public required decimal AmountBam { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
