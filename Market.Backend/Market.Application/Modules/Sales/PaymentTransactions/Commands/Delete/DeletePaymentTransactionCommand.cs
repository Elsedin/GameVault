namespace Market.Application.Modules.Sales.PaymentTransactions.Commands.Delete;

public sealed class DeletePaymentTransactionCommand : IRequest<Unit>
{
    public required int Id { get; set; }
}
