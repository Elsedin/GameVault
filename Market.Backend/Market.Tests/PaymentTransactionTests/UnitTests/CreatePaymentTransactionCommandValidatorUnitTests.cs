using Market.Application.Modules.Sales.PaymentTransactions.Commands.Create;
using Market.Domain.Entities.Sales;

namespace Market.Tests.PaymentTransactionTests.UnitTests;

public class CreatePaymentTransactionCommandValidatorUnitTests
{
    private readonly CreatePaymentTransactionCommandValidator _validator = new();

    [Fact]
    public void Validator_ValidBamCommand_IsValid()
    {
        var result = _validator.Validate(ValidBam());
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_UnsupportedCurrency_IsInvalidOnCurrencyField()
    {
        var command = ValidBam();
        command.CurrencyCode = "USD";

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, e => e.PropertyName == "CurrencyCode");
    }

    [Fact]
    public void Validator_BamWithRateOtherThanOne_IsInvalidOnRateField()
    {
        var command = ValidBam();
        command.ExchangeRateUsed = 1.95583m;

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, e => e.PropertyName == "ExchangeRateUsed");
    }

    [Fact]
    public void Validator_EurWithoutAmountBam_IsInvalid()
    {
        var command = ValidBam();
        command.CurrencyCode = "EUR";
        command.ExchangeRateUsed = 0.51m;
        command.Amount = 10.20m;
        command.AmountBam = 0m;

        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, e => e.PropertyName == "AmountBam");
    }

    private static CreatePaymentTransactionCommand ValidBam() => new()
    {
        OrderId = 1,
        Provider = "Demo",
        Status = PaymentTransactionStatus.Pending,
        CurrencyCode = "BAM",
        Amount = 25m,
        ExchangeRateUsed = 1m,
        AmountBam = 25m
    };
}
