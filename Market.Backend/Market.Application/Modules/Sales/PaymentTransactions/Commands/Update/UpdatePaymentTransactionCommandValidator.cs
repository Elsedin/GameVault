using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.PaymentTransactions.Commands.Update;

public sealed class UpdatePaymentTransactionCommandValidator : AbstractValidator<UpdatePaymentTransactionCommand>
{
    public UpdatePaymentTransactionCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.OrderId).GreaterThan(0);

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.Provider)
            .NotEmpty().WithMessage("Provider is required.")
            .MaximumLength(PaymentTransactionEntity.Constraints.ProviderMaxLength);

        RuleFor(x => x.ProviderPaymentId)
            .MaximumLength(PaymentTransactionEntity.Constraints.ProviderPaymentIdMaxLength);

        RuleFor(x => x.Status).IsInEnum();

        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("Currency is required.")
            .Must(PaymentTransactionRules.IsSupportedCurrency)
            .WithMessage("Currency must be BAM or EUR.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0.");

        RuleFor(x => x.ExchangeRateUsed)
            .GreaterThan(0).WithMessage("Exchange rate must be greater than 0.")
            .Must((cmd, rate) => PaymentTransactionRules.IsValidRate(cmd.CurrencyCode, rate))
            .WithMessage("BAM transactions must use exchange rate 1.");

        RuleFor(x => x.AmountBam)
            .GreaterThan(0).WithMessage("Amount in BAM must be greater than 0.")
            .When(x => PaymentTransactionRules.NormalizeCurrency(x.CurrencyCode) == PaymentTransactionRules.Eur);

        RuleFor(x => x.AmountBam)
            .Equal(x => x.Amount)
            .When(x => PaymentTransactionRules.NormalizeCurrency(x.CurrencyCode) == PaymentTransactionRules.Bam
                       && x.AmountBam != 0)
            .WithMessage("For BAM, AmountBam must equal Amount.");

        RuleFor(x => x.FailureReason)
            .MaximumLength(PaymentTransactionEntity.Constraints.FailureReasonMaxLength);
    }
}
