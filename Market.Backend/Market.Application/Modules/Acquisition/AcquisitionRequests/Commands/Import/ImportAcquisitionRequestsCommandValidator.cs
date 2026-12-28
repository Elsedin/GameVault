using Market.Application.Modules.Acquisition.AcquisitionRequests.ImportExport;

namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Import;

public sealed class ImportAcquisitionRequestsCommandValidator : AbstractValidator<ImportAcquisitionRequestsCommand>
{
    private const string FileFieldName = "File";

    public ImportAcquisitionRequestsCommandValidator()
    {
        RuleFor(x => x.Content)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Odaberite fajl.")
            .Must(content => content.Length <= ImportAcquisitionRequestsCommand.MaxFileSizeBytes)
                .WithMessage("Fajl može imati najviše 2 MB.")
            .OverridePropertyName(FileFieldName);

        RuleFor(x => x.FileName)
            .Must(fileName => AcquisitionRequestFileFormats.FromFileName(fileName) is not null)
            .WithMessage("Dozvoljeni formati su csv, xlsx i json.")
            .OverridePropertyName(FileFieldName);
    }
}
