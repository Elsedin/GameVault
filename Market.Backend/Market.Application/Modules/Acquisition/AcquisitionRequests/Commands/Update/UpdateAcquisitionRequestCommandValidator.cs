namespace Market.Application.Modules.Acquisition.AcquisitionRequests.Commands.Update;

public sealed class UpdateAcquisitionRequestCommandValidator : AbstractValidator<UpdateAcquisitionRequestCommand>
{
    public UpdateAcquisitionRequestCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.ProposedProductName)
            .NotEmpty().WithMessage("Naziv igre je obavezan.")
            .MaximumLength(AcquisitionRequestEntity.Constraints.ProposedProductNameMaxLength)
            .WithMessage($"Naziv igre može imati najviše {AcquisitionRequestEntity.Constraints.ProposedProductNameMaxLength} znakova.");

        RuleFor(x => x.Description)
            .MaximumLength(AcquisitionRequestEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Opis može imati najviše {AcquisitionRequestEntity.Constraints.DescriptionMaxLength} znakova.");

        RuleFor(x => x.ProposedLicenseQty)
            .GreaterThan(0).WithMessage("Količina licenci mora biti veća od 0.");

        RuleFor(x => x.EstimatedCostBam)
            .GreaterThanOrEqualTo(0).WithMessage("Procijenjeni trošak ne može biti negativan.");

        RuleFor(x => x.PublisherId)
            .GreaterThan(0)
            .When(x => x.PublisherId.HasValue);

        RuleFor(x => x.DeveloperStudioId)
            .GreaterThan(0)
            .When(x => x.DeveloperStudioId.HasValue);

        RuleFor(x => x.SupplierId)
            .GreaterThan(0)
            .When(x => x.SupplierId.HasValue);

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Title)
                .NotEmpty().WithMessage("Naziv stavke je obavezan.")
                .MaximumLength(AcquisitionRequestItemEntity.Constraints.TitleMaxLength)
                .WithMessage($"Naziv stavke može imati najviše {AcquisitionRequestItemEntity.Constraints.TitleMaxLength} znakova.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Količina stavke mora biti veća od 0.");

            item.RuleFor(i => i.EstimatedUnitCostBam)
                .GreaterThanOrEqualTo(0).WithMessage("Jedinična cijena stavke ne može biti negativna.");

            item.RuleFor(i => i.ProductId)
                .GreaterThan(0)
                .When(i => i.ProductId.HasValue);
        });
    }
}
