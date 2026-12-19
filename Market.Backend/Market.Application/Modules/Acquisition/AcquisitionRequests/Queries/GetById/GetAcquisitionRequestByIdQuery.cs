namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Queries.GetById;

public sealed class GetAcquisitionRequestByIdQuery : IRequest<GetAcquisitionRequestByIdQueryDto>
{
    public int Id { get; set; }
}
