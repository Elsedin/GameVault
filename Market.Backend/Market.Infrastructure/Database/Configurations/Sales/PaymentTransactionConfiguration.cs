using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransactionEntity>
{
    public void Configure(EntityTypeBuilder<PaymentTransactionEntity> builder)
    {
        builder.ToTable("PaymentTransactions");

        builder.Property(x => x.Provider).IsRequired().HasMaxLength(PaymentTransactionEntity.Constraints.ProviderMaxLength);
        builder.Property(x => x.ProviderPaymentId).HasMaxLength(PaymentTransactionEntity.Constraints.ProviderPaymentIdMaxLength);
        builder.Property(x => x.CurrencyCode).IsRequired().HasMaxLength(PaymentTransactionEntity.Constraints.CurrencyCodeLength);
        builder.Property(x => x.FailureReason).HasMaxLength(PaymentTransactionEntity.Constraints.FailureReasonMaxLength);
        builder.Property(x => x.ExchangeRateUsed)
            .HasPrecision(PaymentTransactionEntity.Constraints.RatePrecision, PaymentTransactionEntity.Constraints.RateScale);

        builder.HasOne(x => x.Order)
            .WithMany(x => x.PaymentTransactions)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
