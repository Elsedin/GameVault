using Market.Application.Modules.Sales.PaymentTransactions.Queries.Report;

namespace Market.Tests.PaymentTransactionTests.UnitTests;

public class GetPaymentTransactionReportQueryValidatorUnitTests
{
    private readonly GetPaymentTransactionReportQueryValidator _validator = new();

    [Fact]
    public void Validator_IdOnly_IsValid()
    {
        var result = _validator.Validate(new GetPaymentTransactionReportQuery { Id = 5 });
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_SameDayDates_IsValid()
    {
        var day = new DateOnly(2026, 12, 22);
        var result = _validator.Validate(new GetPaymentTransactionReportQuery
        {
            DateFrom = day,
            DateTo = day
        });
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_MissingDatesWithoutId_IsInvalid()
    {
        var result = _validator.Validate(new GetPaymentTransactionReportQuery());

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "DateFrom");
        Assert.Contains(result.Errors, e => e.PropertyName == "DateTo");
    }

    [Fact]
    public void Validator_DateFromAfterDateTo_IsInvalid()
    {
        var result = _validator.Validate(new GetPaymentTransactionReportQuery
        {
            DateFrom = new DateOnly(2026, 12, 22),
            DateTo = new DateOnly(2026, 12, 1)
        });

        Assert.Contains(result.Errors, e => e.PropertyName == "DateFrom");
    }

    [Fact]
    public void Validator_NonPositiveId_IsInvalid()
    {
        var result = _validator.Validate(new GetPaymentTransactionReportQuery { Id = 0 });

        Assert.Contains(result.Errors, e => e.PropertyName == "Id");
    }
}
