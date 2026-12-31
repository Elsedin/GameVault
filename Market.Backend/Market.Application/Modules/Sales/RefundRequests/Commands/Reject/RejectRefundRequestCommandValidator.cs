using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Commands.Reject;

public sealed class RejectRefundRequestCommandValidator : AbstractValidator<RejectRefundRequestCommand>
{
    public RejectRefundRequestCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.ReviewComment)
            .MaximumLength(RefundRequestEntity.Constraints.ReviewCommentMaxLength);
    }
}
