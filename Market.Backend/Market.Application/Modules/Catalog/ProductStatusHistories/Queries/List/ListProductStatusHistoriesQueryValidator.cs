namespace Market.Application.Modules.Catalog.ProductStatusHistories.Queries.List;

public sealed class ListProductStatusHistoriesQueryValidator
    : AbstractValidator<ListProductStatusHistoriesQuery>
{
    public ListProductStatusHistoriesQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .When(x => x.ProductId.HasValue);

        RuleFor(x => x.ChangedByUserId)
            .GreaterThan(0)
            .When(x => x.ChangedByUserId.HasValue);

        RuleFor(x => x.FromStatus)
            .IsInEnum()
            .When(x => x.FromStatus.HasValue);

        RuleFor(x => x.ToStatus)
            .IsInEnum()
            .When(x => x.ToStatus.HasValue);

        RuleFor(x => x)
            .Must(x => x.DateFrom is null || x.DateTo is null || x.DateFrom <= x.DateTo)
            .WithMessage("Početni datum ne smije biti poslije krajnjeg datuma.")
            .OverridePropertyName(nameof(ListProductStatusHistoriesQuery.DateFrom));
    }
}
