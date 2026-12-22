using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.List;

public sealed class ListPaymentTransactionsQuery : BasePagedQuery<ListPaymentTransactionsQueryDto>
{
    /// <summary>Search by order number or provider payment id (contains, case-insensitive). (optional)</summary>
    public string? Search { get; init; }

    /// <summary>Only transactions in this status. (optional)</summary>
    public PaymentTransactionStatus? Status { get; init; }

    /// <summary>Only transactions for this order. (optional)</summary>
    public int? OrderId { get; init; }

    /// <summary>Only transactions for this user. (optional)</summary>
    public int? UserId { get; init; }

    /// <summary>BAM or EUR. (optional)</summary>
    public string? CurrencyCode { get; init; }

    /// <summary>Created at or after this UTC instant. (optional)</summary>
    public DateTime? CreatedFromUtc { get; init; }

    /// <summary>Created at or before this UTC instant. (optional)</summary>
    public DateTime? CreatedToUtc { get; init; }

    /// <summary>
    /// Column to sort by: orderNumber, userEmail, status, amount, exchangeRateUsed,
    /// amountBam, createdAtUtc. (optional)
    /// Empty keeps the default newest-first order.
    /// </summary>
    public string? SortBy { get; init; }

    /// <summary>True sorts descending. Used only when SortBy is set.</summary>
    public bool SortDesc { get; init; }
}
