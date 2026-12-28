namespace Market.Application.Modules.Sales.Orders.Commands.Create;

/// <summary>
/// Creates an order from the signed-in user's active cart items (saved-for-later items are skipped).
/// </summary>
public class CreateOrderCommand : IRequest<int>
{
    public string? Note { get; set; }

    /// <summary>Payment currency chosen before payment (BAM or EUR).</summary>
    public string CurrencyCode { get; set; } = "BAM";
}
