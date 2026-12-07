using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder.ToTable("Orders");

        builder.Property(x => x.OrderNumber)
            .IsRequired()
            .HasMaxLength(OrderEntity.Constraints.OrderNumberMaxLength);

        builder.Property(x => x.CurrencyCode)
            .IsRequired()
            .HasMaxLength(OrderEntity.Constraints.CurrencyCodeLength);

        builder.Property(x => x.ExchangeRateUsed)
            .HasPrecision(OrderEntity.Constraints.RatePrecision, OrderEntity.Constraints.RateScale);

        builder.Property(x => x.Note)
            .HasMaxLength(OrderEntity.Constraints.NoteMaxLength);

        builder.HasIndex(x => x.OrderNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
