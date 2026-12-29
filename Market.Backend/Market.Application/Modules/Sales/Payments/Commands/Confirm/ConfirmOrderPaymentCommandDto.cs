using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Payments.Commands.Confirm;

public sealed class ConfirmOrderPaymentCommandDto
{
    public required int TransactionId { get; init; }
    public required int OrderId { get; init; }
    public required PaymentTransactionStatus TransactionStatus { get; init; }
    public required OrderStatusType OrderStatus { get; init; }
    public required string StripeStatus { get; init; }
}
