using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PaymentTransactions;

public static class PaymentTransactionRules
{
    public const string Bam = "BAM";
    public const string Eur = "EUR";

    public static string NormalizeCurrency(string? code)
        => (code ?? string.Empty).Trim().ToUpperInvariant();

    public static bool IsSupportedCurrency(string? code)
    {
        var normalized = NormalizeCurrency(code);
        return normalized is Bam or Eur;
    }

    public static bool IsValidRate(string? currencyCode, decimal exchangeRateUsed)
    {
        if (exchangeRateUsed <= 0)
            return false;

        return NormalizeCurrency(currencyCode) != Bam || exchangeRateUsed == 1m;
    }

    public static decimal ResolveAmountBam(string? currencyCode, decimal amount, decimal amountBam)
        => NormalizeCurrency(currencyCode) == Bam ? amount : amountBam;

    public static bool AreMoneyFieldsLocked(PaymentTransactionStatus status)
        => status == PaymentTransactionStatus.Succeeded;
}
