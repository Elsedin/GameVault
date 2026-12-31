using Market.Application.Modules.Sales.RefundRequests;
using Market.Domain.Entities.Sales;

namespace Market.Tests.RefundTests.UnitTests;

public class RefundRulesUnitTests
{
    [Fact]
    public void IsWithinRequestWindow_AllowsDay14_AndRejectsAfter()
    {
        var paidAt = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

        Assert.True(RefundRules.IsWithinRequestWindow(paidAt, paidAt.AddDays(14)));
        Assert.False(RefundRules.IsWithinRequestWindow(paidAt, paidAt.AddDays(14).AddSeconds(1)));
    }

    [Theory]
    [InlineData(RefundRequestStatus.Pending, true)]
    [InlineData(RefundRequestStatus.Approved, true)]
    [InlineData(RefundRequestStatus.Completed, true)]
    [InlineData(RefundRequestStatus.Rejected, false)]
    public void BlocksNewRequest_OnlyActiveOrCompleted(RefundRequestStatus status, bool expected)
    {
        Assert.Equal(expected, RefundRules.BlocksNewRequest(status));
    }
}
