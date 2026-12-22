namespace Market.Application.Modules.Sales.Orders.Queries.List;

public sealed class ListOrdersQueryValidator : AbstractValidator<ListOrdersQuery>
{
    private static readonly HashSet<string> AllowedSortColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "referenceNumber",
        "customer",
        "orderedAt",
        "totalAmount",
        "status"
    };

    public ListOrdersQueryValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);

        RuleFor(x => x.SortBy)
            .Must(sortBy => AllowedSortColumns.Contains(sortBy!))
            .When(x => !string.IsNullOrWhiteSpace(x.SortBy))
            .WithMessage("SortBy nije podržana kolona.");
    }
}
