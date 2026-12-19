using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PaymentTransactions.Commands.Create;

public sealed class CreatePaymentTransactionCommand : IRequest<int>
{
    public int OrderId { get; set; }

    public int? UserId { get; set; }

    public required string Provider { get; set; }

    public string? ProviderPaymentId { get; set; }

    public PaymentTransactionStatus Status { get; set; } = PaymentTransactionStatus.Pending;

    public required string CurrencyCode { get; set; }

    public decimal Amount { get; set; }

    public decimal ExchangeRateUsed { get; set; }

    public decimal AmountBam { get; set; }

    public string? FailureReason { get; set; }

    public DateTime? CompletedAtUtc { get; set; }
}
