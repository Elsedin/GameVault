namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.Report;

public sealed class GetPaymentTransactionReportQueryValidator : AbstractValidator<GetPaymentTransactionReportQuery>
{
    public GetPaymentTransactionReportQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .When(x => x.Id.HasValue)
            .WithMessage("Transaction ID must be greater than 0.");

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
                .OverridePropertyName(nameof(GetPaymentTransactionReportQuery.DateFrom));
        });
    }
}
