namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;

public sealed class ListAcquisitionRequestsQueryValidator : AbstractValidator<ListAcquisitionRequestsQuery>
{
    private static readonly HashSet<string> AllowedSortColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "requestNumber",
        "proposedProductName",
        "supplierName",
        "proposedLicenseQty",
        "estimatedCostBam",
        "status",
        "createdAtUtc"
    };

    public ListAcquisitionRequestsQueryValidator()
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
