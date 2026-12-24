namespace Market.Application.Modules.Catalog.ProductStatusHistories.Queries.GetById;

public sealed class GetProductStatusHistoryByIdQueryValidator
    : AbstractValidator<GetProductStatusHistoryByIdQuery>
{
    public GetProductStatusHistoryByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
