using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;

public sealed class GetPaymentTransactionByIdQueryDto
{
    public required int Id { get; init; }
    public required int OrderId { get; init; }
    public required string? OrderNumber { get; init; }
    public required int UserId { get; init; }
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
    public required DateTime? ModifiedAtUtc { get; init; }
    public required DateTime? CompletedAtUtc { get; init; }
}
