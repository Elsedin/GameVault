namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Delete;

public sealed class DeleteAcquisitionRequestCommandValidator : AbstractValidator<DeleteAcquisitionRequestCommand>
{
    public DeleteAcquisitionRequestCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
