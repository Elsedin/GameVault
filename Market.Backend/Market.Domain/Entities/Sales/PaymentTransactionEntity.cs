using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// One payment attempt for an order. The charged currency, amount and rate are stored on the row
/// and are not changed after a successful payment.
/// </summary>
public class PaymentTransactionEntity : BaseEntity
{
    public int OrderId { get; set; }

    public OrderEntity? Order { get; set; }

    public int UserId { get; set; }

    public MarketUserEntity? User { get; set; }

    public string Provider { get; set; } = string.Empty;

    public string? ProviderPaymentId { get; set; }

    public PaymentTransactionStatus Status { get; set; }

    /// <summary>Currency code stored with the charge (BAM or EUR). Not a foreign key.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public decimal ExchangeRateUsed { get; set; }

    public decimal AmountBam { get; set; }

    public string? FailureReason { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public ICollection<RefundRequestEntity> RefundRequests { get; private set; } = new List<RefundRequestEntity>();

    public static class Constraints
    {
        public const int ProviderMaxLength = 50;
        public const int ProviderPaymentIdMaxLength = 200;
        public const int CurrencyCodeLength = 3;
        public const int FailureReasonMaxLength = 500;
        public const int RatePrecision = 18;
        public const int RateScale = 6;
    }
}
