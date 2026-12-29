namespace Market.Application.Modules.Sales.Payments.Commands.Start;

/// <summary>Starts a Stripe card payment for the signed-in customer's unpaid order.</summary>
public sealed class StartOrderPaymentCommand : IRequest<StartOrderPaymentCommandDto>
{
    public int OrderId { get; set; }
}
