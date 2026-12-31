namespace Market.Application.Modules.Sales.RefundRequests.Queries.List;

public sealed class ListRefundRequestsQueryValidator : AbstractValidator<ListRefundRequestsQuery>
{
    private static readonly HashSet<string> AllowedSortColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "orderNumber",
        "userEmail",
        "status",
        "refundAmount",
        "requestedAtUtc"
    };

    public ListRefundRequestsQueryValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);

        RuleFor(x => x.SortBy)
            .Must(sortBy => AllowedSortColumns.Contains(sortBy!))
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy))
            .WithMessage("SortBy is not a supported column.");
    }
}
