using Market.Application.Modules.Sales.Orders;
using Market.Domain.Entities.Sales;

namespace Market.Tests.OrderTests.UnitTests;

public class OrderCurrencyRulesUnitTests
{
    [Theory]
    [InlineData(OrderStatusType.Draft)]
    [InlineData(OrderStatusType.PendingPayment)]
    public void CanChangeCurrency_BeforePayment_IsAllowed(OrderStatusType status)
    {
        Assert.True(OrderCurrencyRules.CanChangeCurrency(status));
    }

    [Theory]
    [InlineData(OrderStatusType.Paid)]
    [InlineData(OrderStatusType.Refunded)]
    [InlineData(OrderStatusType.Cancelled)]
    public void CanChangeCurrency_AfterPaymentOrCancel_IsBlocked(OrderStatusType status)
    {
        Assert.False(OrderCurrencyRules.CanChangeCurrency(status));
    }

    [Theory]
    [InlineData("BAM", true)]
    [InlineData(" eur ", true)]
    [InlineData("USD", false)]
    [InlineData("", false)]
    public void IsSupported_OnlyBamAndEur(string code, bool expected)
    {
        Assert.Equal(expected, OrderCurrencyRules.IsSupported(code));
    }
}
