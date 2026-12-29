namespace Market.Application.Modules.Sales.Payments.Commands.Confirm;

/// <summary>Reads the Stripe payment result and, if it succeeded, marks the order as paid.</summary>
public sealed class ConfirmOrderPaymentCommand : IRequest<ConfirmOrderPaymentCommandDto>
{
    public int TransactionId { get; set; }
}
