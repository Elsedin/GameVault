namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Report;

public sealed class GetAcquisitionRequestReportQueryValidator : AbstractValidator<GetAcquisitionRequestReportQuery>
{
    public GetAcquisitionRequestReportQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .When(x => x.Id.HasValue)
            .WithMessage("ID zahtjeva mora biti veći od 0.");

        When(x => !x.Id.HasValue, () =>
        {
            RuleFor(x => x.DateFrom)
                .NotNull()
                .WithMessage("Početni datum je obavezan ako ID nije unesen.");

            RuleFor(x => x.DateTo)
                .NotNull()
                .WithMessage("Krajnji datum je obavezan ako ID nije unesen.");

            RuleFor(x => x)
                .Must(x => x.DateFrom is null || x.DateTo is null || x.DateFrom <= x.DateTo)
                .WithMessage("Početni datum ne smije biti poslije krajnjeg datuma.")
                .OverridePropertyName(nameof(GetAcquisitionRequestReportQuery.DateFrom));
        });
    }
}
