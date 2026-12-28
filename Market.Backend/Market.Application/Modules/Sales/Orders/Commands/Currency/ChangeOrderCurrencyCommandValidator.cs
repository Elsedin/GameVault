namespace Market.Application.Modules.Sales.Orders.Commands.Currency;

public sealed class ChangeOrderCurrencyCommandValidator : AbstractValidator<ChangeOrderCurrencyCommand>
{
    public ChangeOrderCurrencyCommandValidator()
    {
        RuleFor(x => x.CurrencyCode)
            .Must(OrderCurrencyRules.IsSupported)
            .WithMessage("Valuta plaćanja mora biti BAM ili EUR.");
    }
}
