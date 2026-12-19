namespace Market.Application.Modules.Sales.PaymentTransactions.Queries.GetById;

public sealed class GetPaymentTransactionByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetPaymentTransactionByIdQuery, GetPaymentTransactionByIdQueryDto>
{
    public async Task<GetPaymentTransactionByIdQueryDto> Handle(
        GetPaymentTransactionByIdQuery request,
        CancellationToken ct)
    {
        var dto = await ctx.PaymentTransactions
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetPaymentTransactionByIdQueryDto
            {
                Id = x.Id,
                OrderId = x.OrderId,
                OrderNumber = x.Order != null ? x.Order.OrderNumber : null,
                UserId = x.UserId,
                UserEmail = x.User != null ? x.User.Email : null,
                Provider = x.Provider,
                ProviderPaymentId = x.ProviderPaymentId,
                Status = x.Status,
                CurrencyCode = x.CurrencyCode,
                Amount = x.Amount,
                ExchangeRateUsed = x.ExchangeRateUsed,
                AmountBam = x.AmountBam,
                FailureReason = x.FailureReason,
                CreatedAtUtc = x.CreatedAtUtc,
                ModifiedAtUtc = x.ModifiedAtUtc,
                CompletedAtUtc = x.CompletedAtUtc
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null)
            throw new MarketNotFoundException($"Payment transaction (ID={request.Id}) was not found.");

        return dto;
    }
}
