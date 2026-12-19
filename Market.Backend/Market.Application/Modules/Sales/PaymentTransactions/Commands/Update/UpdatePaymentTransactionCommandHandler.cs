namespace Market.Application.Modules.Sales.PaymentTransactions.Commands.Update;

public sealed class UpdatePaymentTransactionCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdatePaymentTransactionCommand, Unit>
{
    public async Task<Unit> Handle(UpdatePaymentTransactionCommand request, CancellationToken ct)
    {
        var entity = await ctx.PaymentTransactions
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Payment transaction (ID={request.Id}) was not found.");

        var order = await ctx.Orders
            .AsNoTracking()
            .Where(o => o.Id == request.OrderId)
            .Select(o => new { o.Id, o.UserId })
            .FirstOrDefaultAsync(ct);

        if (order is null)
            throw new MarketNotFoundException($"Order (ID={request.OrderId}) was not found.");

        if (request.UserId is int userId && userId != order.UserId)
            throw new MarketConflictException("UserId must match the customer on the order.");

        var currency = PaymentTransactionRules.NormalizeCurrency(request.CurrencyCode);
        var amountBam = PaymentTransactionRules.ResolveAmountBam(currency, request.Amount, request.AmountBam);

        if (PaymentTransactionRules.AreMoneyFieldsLocked(entity.Status) &&
            (entity.Amount != request.Amount ||
             entity.CurrencyCode != currency ||
             entity.ExchangeRateUsed != request.ExchangeRateUsed ||
             entity.AmountBam != amountBam ||
             entity.OrderId != request.OrderId))
        {
            throw new MarketBusinessRuleException(
                "payment.succeeded.locked",
                "A succeeded payment cannot change amount, currency, exchange rate, or order.");
        }

        entity.OrderId = order.Id;
        entity.UserId = order.UserId;
        entity.Provider = request.Provider.Trim();
        entity.ProviderPaymentId = string.IsNullOrWhiteSpace(request.ProviderPaymentId)
            ? null
            : request.ProviderPaymentId.Trim();
        entity.Status = request.Status;
        entity.CurrencyCode = currency;
        entity.Amount = request.Amount;
        entity.ExchangeRateUsed = request.ExchangeRateUsed;
        entity.AmountBam = amountBam;
        entity.FailureReason = string.IsNullOrWhiteSpace(request.FailureReason)
            ? null
            : request.FailureReason.Trim();
        entity.CompletedAtUtc = request.CompletedAtUtc;

        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
