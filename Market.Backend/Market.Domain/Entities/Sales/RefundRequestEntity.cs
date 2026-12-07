using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// Full refund request for one paid order. The refund uses the currency and rate stored on the original payment.
/// </summary>
public class RefundRequestEntity : BaseEntity
{
    public int OrderId { get; set; }

    public OrderEntity? Order { get; set; }

    public int UserId { get; set; }

    public MarketUserEntity? User { get; set; }

    public int PaymentTransactionId { get; set; }

    public PaymentTransactionEntity? PaymentTransaction { get; set; }

    public string Reason { get; set; } = string.Empty;

    public RefundRequestStatus Status { get; set; }

    public DateTime RequestedAtUtc { get; set; }

    public int? ReviewedByUserId { get; set; }

    public MarketUserEntity? ReviewedByUser { get; set; }

    public DateTime? ReviewedAtUtc { get; set; }

    public string? ReviewComment { get; set; }

    /// <summary>Original payment currency. Not a foreign key.</summary>
    public string RefundCurrencyCode { get; set; } = string.Empty;

    public decimal RefundAmount { get; set; }

    public decimal ExchangeRateUsed { get; set; }

    public string? ProviderRefundId { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public static class Constraints
    {
        public const int ReasonMaxLength = 1000;
        public const int ReviewCommentMaxLength = 1000;
        public const int CurrencyCodeLength = 3;
        public const int ProviderRefundIdMaxLength = 200;
        public const int RatePrecision = 18;
        public const int RateScale = 6;
    }
}
