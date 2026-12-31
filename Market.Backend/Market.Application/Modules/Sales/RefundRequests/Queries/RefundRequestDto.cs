using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Queries;

public sealed class RefundRequestDto
{
    public required int Id { get; init; }
    public required int OrderId { get; init; }
    public string? OrderNumber { get; init; }
    public required int UserId { get; init; }
    public string? UserEmail { get; init; }
    public required int PaymentTransactionId { get; init; }
    public required string Reason { get; init; }
    public required RefundRequestStatus Status { get; init; }
    public required DateTime RequestedAtUtc { get; init; }
    public DateTime? ReviewedAtUtc { get; init; }
    public string? ReviewComment { get; init; }
    public required string RefundCurrencyCode { get; init; }
    public required decimal RefundAmount { get; init; }
    public required decimal ExchangeRateUsed { get; init; }
    public string? ProviderRefundId { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
}
