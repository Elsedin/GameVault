namespace Market.Application.Modules.Sales.Orders.Commands.Currency;

public sealed class ChangeOrderCurrencyCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    ICurrencyConverter currencyConverter)
    : IRequestHandler<ChangeOrderCurrencyCommand>
{
    public async Task Handle(ChangeOrderCurrencyCommand request, CancellationToken ct)
    {
        var q = ctx.Orders.Where(x => x.Id == request.Id);

        if (!currentUser.IsAdmin)
        {
            q = q.Where(x => x.UserId == currentUser.UserId);
        }

        var order = await q.FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Narudžba (ID={request.Id}) nije pronađena.");

        if (!OrderCurrencyRules.CanChangeCurrency(order.Status))
        {
            throw new MarketBusinessRuleException("order.currency.locked",
                $"Valuta narudžbe {order.OrderNumber} se može promijeniti samo prije plaćanja.");
        }

        await OrderCurrencyRules.ApplyCurrencyAsync(order, request.CurrencyCode, currencyConverter, ct);

        await ctx.SaveChangesAsync(ct);
    }
}
