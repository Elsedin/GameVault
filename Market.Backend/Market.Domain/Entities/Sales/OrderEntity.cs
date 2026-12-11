using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// A customer order. Currency and the rate used at checkout are stored on the order.
/// </summary>
public class OrderEntity : BaseEntity
{
    public required string OrderNumber { get; set; }

    public required int UserId { get; set; }

    public MarketUserEntity? User { get; set; }

    public required DateTime OrderedAtUtc { get; set; }

    public DateTime? PaidAtUtc { get; set; }

    public required OrderStatusType Status { get; set; }

    /// <summary>Currency selected before payment (BAM or EUR). Not a foreign key.</summary>
    public string CurrencyCode { get; set; } = "BAM";

    public decimal ExchangeRateUsed { get; set; } = 1m;

    public required decimal TotalAmount { get; set; }

    public decimal TotalAmountBam { get; set; }

    public string? Note { get; set; }

    public IReadOnlyCollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();

    public ICollection<PaymentTransactionEntity> PaymentTransactions { get; private set; } = new List<PaymentTransactionEntity>();

    public ICollection<RefundRequestEntity> RefundRequests { get; private set; } = new List<RefundRequestEntity>();

    public static class Constraints
    {
        public const int OrderNumberMaxLength = 30;
        public const int CurrencyCodeLength = 3;
        public const int NoteMaxLength = 1000;
        public const int RatePrecision = 18;
        public const int RateScale = 6;
    }
}
