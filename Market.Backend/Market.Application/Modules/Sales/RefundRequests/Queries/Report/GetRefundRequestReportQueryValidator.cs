namespace Market.Application.Modules.Sales.RefundRequests.Queries.Report;

public sealed class GetRefundRequestReportQueryValidator : AbstractValidator<GetRefundRequestReportQuery>
{
    public GetRefundRequestReportQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .When(x => x.Id.HasValue)
            .WithMessage("Refund request ID must be greater than 0.");

        When(x => !x.Id.HasValue, () =>
        {
            RuleFor(x => x.DateFrom)
                .NotNull()
                .WithMessage("Start date is required when ID is not set.");

            RuleFor(x => x.DateTo)
                .NotNull()
                .WithMessage("End date is required when ID is not set.");

            RuleFor(x => x)
                .Must(x => x.DateFrom is null || x.DateTo is null || x.DateFrom <= x.DateTo)
                .WithMessage("Start date cannot be after end date.")
                .OverridePropertyName(nameof(GetRefundRequestReportQuery.DateFrom));
        });
    }
}
