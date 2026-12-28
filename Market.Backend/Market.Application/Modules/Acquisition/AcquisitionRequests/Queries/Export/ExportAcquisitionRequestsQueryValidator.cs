using Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.Export;

public sealed class ExportAcquisitionRequestsQueryValidator : AbstractValidator<ExportAcquisitionRequestsQuery>
{
    public ExportAcquisitionRequestsQueryValidator()
    {
        RuleFor(x => x.Format)
            .NotEmpty().WithMessage("Format je obavezan.")
            .Must(AcquisitionRequestFileFormats.IsSupported)
            .WithMessage("Format mora biti csv, xlsx ili json.");

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);
    }
}
