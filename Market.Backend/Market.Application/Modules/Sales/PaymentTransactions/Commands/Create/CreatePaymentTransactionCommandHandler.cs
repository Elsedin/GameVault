using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PaymentTransactions.Commands.Create;

public sealed class CreatePaymentTransactionCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreatePaymentTransactionCommand, int>
{
    public async Task<int> Handle(CreatePaymentTransactionCommand request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .AsNoTracking()
            .Where(o => o.Id == request.OrderId)
            .Select(o => new { o.Id, o.UserId })
            .FirstOrDefaultAsync(ct);

        if (order is null)
            throw new MarketNotFoundException($"Order (ID={request.OrderId}) was not found.");

        if (request.UserId is int userId && userId != order.UserId)
            throw new MarketConflictException("UserId must match the customer on the order.");

        if (request.UserId is null &&
            !await ctx.Users.AnyAsync(u => u.Id == order.UserId, ct))
        {
            throw new MarketNotFoundException($"User (ID={order.UserId}) was not found.");
        }

        var currency = PaymentTransactionRules.NormalizeCurrency(request.CurrencyCode);
        var amountBam = PaymentTransactionRules.ResolveAmountBam(currency, request.Amount, request.AmountBam);

        var entity = new PaymentTransactionEntity
        {
            OrderId = order.Id,
            UserId = order.UserId,
            Provider = request.Provider.Trim(),
            ProviderPaymentId = string.IsNullOrWhiteSpace(request.ProviderPaymentId)
                ? null
                : request.ProviderPaymentId.Trim(),
            Status = request.Status,
            CurrencyCode = currency,
            Amount = request.Amount,
            ExchangeRateUsed = request.ExchangeRateUsed,
            AmountBam = amountBam,
            FailureReason = string.IsNullOrWhiteSpace(request.FailureReason)
                ? null
                : request.FailureReason.Trim(),
            CompletedAtUtc = request.CompletedAtUtc
        };

        ctx.PaymentTransactions.Add(entity);
        await ctx.SaveChangesAsync(ct);

        return entity.Id;
    }
}
