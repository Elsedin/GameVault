namespace Market.Application.Modules.Catalog.Products.Commands.Update;

public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(ProductEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {ProductEntity.Constraints.NameMaxLength} znakova.");

        RuleFor(x => x.Description)
            .MaximumLength(ProductEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Opis može imati najviše {ProductEntity.Constraints.DescriptionMaxLength} znakova.");

        RuleFor(x => x.PriceBam)
            .GreaterThanOrEqualTo(0).WithMessage("Cijena ne može biti negativna.");

        RuleFor(x => x.AvailableLicenseCount)
            .GreaterThanOrEqualTo(0).WithMessage("Broj dostupnih licenci ne može biti negativan.");

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue);

        RuleFor(x => x.PublisherId)
            .GreaterThan(0)
            .When(x => x.PublisherId.HasValue);

        RuleFor(x => x.DeveloperStudioId)
            .GreaterThan(0)
            .When(x => x.DeveloperStudioId.HasValue);

        RuleForEach(x => x.GenreIds)
            .GreaterThan(0);

        RuleFor(x => x.StatusChangeReason)
            .MaximumLength(ProductStatusHistoryEntity.Constraints.ReasonMaxLength)
            .WithMessage($"Razlog može imati najviše {ProductStatusHistoryEntity.Constraints.ReasonMaxLength} znakova.");
    }
}
