using Market.Application.Modules.Sales.Payments.Commands.Confirm;
using Market.Application.Modules.Sales.Payments.Commands.Start;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class PaymentsController(ISender sender) : ControllerBase
{
    /// <summary>Starts a card payment for the signed-in customer's unpaid order.</summary>
    [HttpPost("orders/{orderId:int}")]
    public async Task<StartOrderPaymentCommandDto> Start(int orderId, CancellationToken ct)
    {
        return await sender.Send(new StartOrderPaymentCommand { OrderId = orderId }, ct);
    }

    /// <summary>Confirms the Stripe result and marks the order paid when the payment succeeded.</summary>
    [HttpPost("{transactionId:int}/confirm")]
    public async Task<ConfirmOrderPaymentCommandDto> Confirm(int transactionId, CancellationToken ct)
    {
        return await sender.Send(new ConfirmOrderPaymentCommand { TransactionId = transactionId }, ct);
    }
}
