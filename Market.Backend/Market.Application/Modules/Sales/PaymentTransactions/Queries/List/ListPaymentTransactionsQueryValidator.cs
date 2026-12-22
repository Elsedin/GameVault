namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.List;

public sealed class ListPaymentTransactionsQueryValidator : AbstractValidator<ListPaymentTransactionsQuery>
{
    private static readonly HashSet<string> AllowedSortColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "orderNumber",
        "userEmail",
        "status",
        "amount",
        "exchangeRateUsed",
        "amountBam",
        "createdAtUtc"
    };

    public ListPaymentTransactionsQueryValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);

        RuleFor(x => x.SortBy)
            .Must(sortBy => AllowedSortColumns.Contains(sortBy!))
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy))
            .WithMessage("SortBy nije podržana kolona.");

        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .When(x => x.OrderId.HasValue);

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.CurrencyCode)
            .Must(PaymentTransactionRules.IsSupportedCurrency)
            .WithMessage("Currency must be BAM or EUR.")
            .When(x => !string.IsNullOrWhiteSpace(x.CurrencyCode));

        RuleFor(x => x.CreatedToUtc)
            .GreaterThanOrEqualTo(x => x.CreatedFromUtc)
            .When(x => x.CreatedFromUtc.HasValue && x.CreatedToUtc.HasValue)
            .WithMessage("CreatedToUtc must be on or after CreatedFromUtc.");
    }
}
