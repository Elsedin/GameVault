namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;

public sealed class GetAcquisitionRequestByIdQueryValidator : AbstractValidator<GetAcquisitionRequestByIdQuery>
{
    public GetAcquisitionRequestByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
