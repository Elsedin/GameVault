using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.RefundRequests.Commands.Create;

public sealed class CreateRefundRequestCommandValidator : AbstractValidator<CreateRefundRequestCommand>
{
    public CreateRefundRequestCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Reason is required.")
            .MaximumLength(RefundRequestEntity.Constraints.ReasonMaxLength);
    }
}
