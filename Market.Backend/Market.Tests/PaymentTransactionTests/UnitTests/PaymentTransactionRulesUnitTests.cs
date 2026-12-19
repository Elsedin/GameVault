using Market.Application.Modules.Sales.PaymentTransactions;
using Market.Domain.Entities.Sales;

namespace Market.Tests.PaymentTransactionTests.UnitTests;

public class PaymentTransactionRulesUnitTests
{
    [Theory]
    [InlineData("bam", "BAM")]
    [InlineData(" eur ", "EUR")]
    public void NormalizeCurrency_TrimsAndUppercases(string input, string expected)
    {
        Assert.Equal(expected, PaymentTransactionRules.NormalizeCurrency(input));
    }

    [Theory]
    [InlineData("BAM")]
    [InlineData("eur")]
    public void IsSupportedCurrency_BamAndEur_AreAccepted(string code)
    {
        Assert.True(PaymentTransactionRules.IsSupportedCurrency(code));
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("")]
    [InlineData(null)]
    public void IsSupportedCurrency_OtherCodes_AreRejected(string? code)
    {
        Assert.False(PaymentTransactionRules.IsSupportedCurrency(code));
    }

    [Fact]
    public void IsValidRate_BamRequiresRateOne()
    {
        Assert.True(PaymentTransactionRules.IsValidRate("BAM", 1m));
        Assert.False(PaymentTransactionRules.IsValidRate("BAM", 1.95583m));
        Assert.True(PaymentTransactionRules.IsValidRate("EUR", 0.51m));
        Assert.False(PaymentTransactionRules.IsValidRate("EUR", 0m));
    }

    [Fact]
    public void ResolveAmountBam_ForBam_UsesChargedAmount()
    {
        Assert.Equal(19.99m, PaymentTransactionRules.ResolveAmountBam("BAM", 19.99m, 0m));
        Assert.Equal(40m, PaymentTransactionRules.ResolveAmountBam("EUR", 20.40m, 40m));
    }

    [Fact]
    public void AreMoneyFieldsLocked_OnlyAfterSucceeded()
    {
        Assert.True(PaymentTransactionRules.AreMoneyFieldsLocked(PaymentTransactionStatus.Succeeded));
        Assert.False(PaymentTransactionRules.AreMoneyFieldsLocked(PaymentTransactionStatus.Pending));
        Assert.False(PaymentTransactionRules.AreMoneyFieldsLocked(PaymentTransactionStatus.Failed));
    }
}
