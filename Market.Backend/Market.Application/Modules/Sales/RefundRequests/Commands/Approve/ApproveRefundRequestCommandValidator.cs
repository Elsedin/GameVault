using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Commands.Approve;

public sealed class ApproveRefundRequestCommandValidator : AbstractValidator<ApproveRefundRequestCommand>
{
    public ApproveRefundRequestCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.ReviewComment)
            .MaximumLength(RefundRequestEntity.Constraints.ReviewCommentMaxLength);
    }
}
