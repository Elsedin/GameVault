namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Delete;

public sealed class DeleteAcquisitionRequestCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
