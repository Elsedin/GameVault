using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Commands.Reject;

public sealed class RejectRefundRequestCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<RejectRefundRequestCommand>
{
    public async Task Handle(RejectRefundRequestCommand request, CancellationToken ct)
    {
        var adminId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("User is not signed in.");

        var refund = await ctx.RefundRequests.FirstOrDefaultAsync(r => r.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Refund request (ID={request.Id}) was not found.");

        if (!RefundRules.CanReview(refund.Status))
        {
            throw new MarketBusinessRuleException(
                "refund.notPending",
                "Only a pending refund request can be rejected.");
        }

        refund.Status = RefundRequestStatus.Rejected;
        refund.ReviewedByUserId = adminId;
        refund.ReviewedAtUtc = DateTime.UtcNow;
        refund.ReviewComment = string.IsNullOrWhiteSpace(request.ReviewComment)
            ? null
            : request.ReviewComment.Trim();

        await ctx.SaveChangesAsync(ct);
    }
}
