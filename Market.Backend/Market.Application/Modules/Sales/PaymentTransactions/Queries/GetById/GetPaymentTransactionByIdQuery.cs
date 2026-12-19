namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;

public sealed class GetPaymentTransactionByIdQuery : IRequest<GetPaymentTransactionByIdQueryDto>
{
    public int Id { get; set; }
}
