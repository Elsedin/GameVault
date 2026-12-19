namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;

public sealed class GetPaymentTransactionByIdQueryValidator : AbstractValidator<GetPaymentTransactionByIdQuery>
{
    public GetPaymentTransactionByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
