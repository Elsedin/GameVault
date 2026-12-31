using Market.Application.Modules.Sales.RefundRequests.Queries.Report;

namespace Market.Tests.RefundTests.UnitTests;

public class GetRefundRequestReportQueryValidatorUnitTests
{
    private readonly GetRefundRequestReportQueryValidator _validator = new();

    [Fact]
    public void Validator_IdOnly_IsValid()
    {
        var result = _validator.Validate(new GetRefundRequestReportQuery { Id = 5 });
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_SameDayDates_IsValid()
    {
        var day = new DateOnly(2026, 12, 22);
        var result = _validator.Validate(new GetRefundRequestReportQuery
        {
            DateFrom = day,
            DateTo = day
        });
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_MissingDatesWithoutId_IsInvalid()
    {
        var result = _validator.Validate(new GetRefundRequestReportQuery());

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "DateFrom");
        Assert.Contains(result.Errors, e => e.PropertyName == "DateTo");
    }

    [Fact]
    public void Validator_DateFromAfterDateTo_IsInvalid()
    {
        var result = _validator.Validate(new GetRefundRequestReportQuery
        {
            DateFrom = new DateOnly(2026, 12, 22),
            DateTo = new DateOnly(2026, 12, 1)
        });

        Assert.Contains(result.Errors, e => e.PropertyName == "DateFrom");
    }

    [Fact]
    public void Validator_NonPositiveId_IsInvalid()
    {
        var result = _validator.Validate(new GetRefundRequestReportQuery { Id = 0 });

        Assert.Contains(result.Errors, e => e.PropertyName == "Id");
    }
}
