namespace Market.Application.Modules.Sales.PaymentTransactions.Commands.Delete;

public sealed class DeletePaymentTransactionCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeletePaymentTransactionCommand, Unit>
{
    public async Task<Unit> Handle(DeletePaymentTransactionCommand request, CancellationToken ct)
    {
        if (!currentUser.IsAdmin)
            throw new MarketForbiddenException("Only an administrator can delete payment transactions.");

        var entity = await ctx.PaymentTransactions
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new MarketNotFoundException($"Payment transaction (ID={request.Id}) was not found.");

        var hasRefunds = await ctx.RefundRequests
            .AnyAsync(r => r.PaymentTransactionId == entity.Id, ct);

        if (hasRefunds)
        {
            throw new MarketConflictException(
                "This payment transaction cannot be deleted because a refund request exists.");
        }

        ctx.PaymentTransactions.Remove(entity);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
