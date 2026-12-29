using Market.Application.Modules.Sales.Payments;
using Market.Domain.Entities.Sales;

namespace Market.Tests.PaymentTests.UnitTests;

public class StripePaymentRulesUnitTests
{
    [Theory]
    [InlineData(19.56, 1956)]
    [InlineData(10.00, 1000)]
    [InlineData(0.01, 1)]
    public void ToMinorUnits_UsesTwoDecimals(decimal amount, long expected)
    {
        Assert.Equal(expected, StripePaymentRules.ToMinorUnits(amount));
    }

    [Theory]
    [InlineData(OrderStatusType.Draft, true)]
    [InlineData(OrderStatusType.PendingPayment, true)]
    [InlineData(OrderStatusType.Paid, false)]
    [InlineData(OrderStatusType.Cancelled, false)]
    public void CanStartPayment_OnlyBeforePayment(OrderStatusType status, bool expected)
    {
        Assert.Equal(expected, StripePaymentRules.CanStartPayment(status));
    }

    [Fact]
    public void AmountMatches_ComparesMinorUnitsAndCurrency()
    {
        Assert.True(StripePaymentRules.AmountMatches(10.00m, "EUR", 1000, "eur"));
        Assert.False(StripePaymentRules.AmountMatches(10.00m, "EUR", 1000, "bam"));
        Assert.False(StripePaymentRules.AmountMatches(10.00m, "EUR", 999, "eur"));
    }
}
