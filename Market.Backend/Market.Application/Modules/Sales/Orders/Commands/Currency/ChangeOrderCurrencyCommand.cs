namespace Market.Application.Modules.Sales.Orders.Commands.Currency;

/// <summary>
/// Changes the payment currency of an unpaid order; the total is converted again with the current rate.
/// </summary>
public class ChangeOrderCurrencyCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
}
