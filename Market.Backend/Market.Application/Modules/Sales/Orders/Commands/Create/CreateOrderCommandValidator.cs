using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Create;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.Note)
            .MaximumLength(OrderEntity.Constraints.NoteMaxLength)
            .WithMessage($"Napomena može imati najviše {OrderEntity.Constraints.NoteMaxLength} znakova.");
    }
}
