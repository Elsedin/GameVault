namespace Market.Application.Modules.Catalog.ProductStatusHistories.Queries.GetById;

public sealed class GetProductStatusHistoryByIdQuery : IRequest<GetProductStatusHistoryByIdQueryDto>
{
    public int Id { get; set; }
}
