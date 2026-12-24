using Market.Application.Modules.Catalog.ProductStatusHistories.Queries.List;
using Market.Domain.Entities.Catalog;

namespace Market.Tests.ProductStatusHistoryTests.UnitTests;

public class ListProductStatusHistoriesQueryValidatorUnitTests
{
    private readonly ListProductStatusHistoriesQueryValidator _validator = new();

    [Fact]
    public void Validator_EmptyFilters_IsValid()
    {
        var result = _validator.Validate(new ListProductStatusHistoriesQuery());
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_SameDayDates_IsValid()
    {
        var day = new DateOnly(2026, 12, 24);
        var result = _validator.Validate(new ListProductStatusHistoriesQuery
        {
            DateFrom = day,
            DateTo = day,
            ToStatus = ProductStatus.Published
        });
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_DateFromAfterDateTo_IsInvalid()
    {
        var result = _validator.Validate(new ListProductStatusHistoriesQuery
        {
            DateFrom = new DateOnly(2026, 12, 25),
            DateTo = new DateOnly(2026, 12, 24)
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "DateFrom");
    }
}
