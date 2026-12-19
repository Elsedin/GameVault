namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.List;

public sealed class ListAcquisitionRequestsQueryValidator : AbstractValidator<ListAcquisitionRequestsQuery>
{
    public ListAcquisitionRequestsQueryValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);
    }
}
