using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class RefundRequestConfiguration : IEntityTypeConfiguration<RefundRequestEntity>
{
    public void Configure(EntityTypeBuilder<RefundRequestEntity> builder)
    {
        builder.ToTable("RefundRequests");

        builder.Property(x => x.Reason).IsRequired().HasMaxLength(RefundRequestEntity.Constraints.ReasonMaxLength);
        builder.Property(x => x.ReviewComment).HasMaxLength(RefundRequestEntity.Constraints.ReviewCommentMaxLength);
        builder.Property(x => x.RefundCurrencyCode).IsRequired().HasMaxLength(RefundRequestEntity.Constraints.CurrencyCodeLength);
        builder.Property(x => x.ProviderRefundId).HasMaxLength(RefundRequestEntity.Constraints.ProviderRefundIdMaxLength);
        builder.Property(x => x.ExchangeRateUsed)
            .HasPrecision(RefundRequestEntity.Constraints.RatePrecision, RefundRequestEntity.Constraints.RateScale);

        builder.HasOne(x => x.Order)
            .WithMany(x => x.RefundRequests)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ReviewedByUser)
            .WithMany()
            .HasForeignKey(x => x.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PaymentTransaction)
            .WithMany(x => x.RefundRequests)
            .HasForeignKey(x => x.PaymentTransactionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
