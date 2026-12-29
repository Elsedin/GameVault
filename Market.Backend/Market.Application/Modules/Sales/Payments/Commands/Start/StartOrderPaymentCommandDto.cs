namespace Market.Application.Modules.Sales.Payments.Commands.Start;

public sealed class StartOrderPaymentCommandDto
{
    public required int TransactionId { get; init; }
    public required int OrderId { get; init; }
    public required string ClientSecret { get; init; }
    public required string PublishableKey { get; init; }
    public required decimal Amount { get; init; }
    public required string CurrencyCode { get; init; }
}
