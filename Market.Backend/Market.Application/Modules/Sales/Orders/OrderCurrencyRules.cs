using Market.Application.Modules.Sales.PaymentTransactions;
using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders;

/// <summary>
/// Payment currency of an order. Item prices stay in BAM; the order total is converted
/// from <see cref="OrderEntity.TotalAmountBam"/> with the currency converter, and the applied rate is stored.
/// </summary>
public static class OrderCurrencyRules
{
    public static bool IsSupported(string? currencyCode)
        => PaymentTransactionRules.IsSupportedCurrency(currencyCode);

    /// <summary>The currency can be changed only before payment.</summary>
    public static bool CanChangeCurrency(OrderStatusType status)
        => status is OrderStatusType.Draft or OrderStatusType.PendingPayment;

    /// <summary>
    /// Converts the BAM total into <paramref name="currencyCode"/> with the current rate and stores
    /// the currency, the rate and the converted total on the order.
    /// </summary>
    public static async Task ApplyCurrencyAsync(
        OrderEntity order,
        string currencyCode,
        ICurrencyConverter converter,
        CancellationToken ct)
    {
        var conversion = await converter.ConvertAsync(
            order.TotalAmountBam,
            PaymentTransactionRules.Bam,
            PaymentTransactionRules.NormalizeCurrency(currencyCode),
            ct: ct);

        order.CurrencyCode = conversion.To;
        order.ExchangeRateUsed = conversion.Rate;
        order.TotalAmount = conversion.ConvertedAmount;
    }
}
