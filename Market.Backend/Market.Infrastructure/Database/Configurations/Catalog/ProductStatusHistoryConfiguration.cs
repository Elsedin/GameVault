namespace Market.Infrastructure.Database.Configurations.Catalog;

public class ProductStatusHistoryConfiguration : IEntityTypeConfiguration<ProductStatusHistoryEntity>
{
    public void Configure(EntityTypeBuilder<ProductStatusHistoryEntity> builder)
    {
        builder.ToTable("ProductStatusHistories");

        builder.Property(x => x.Reason)
            .IsRequired()
            .HasMaxLength(ProductStatusHistoryEntity.Constraints.ReasonMaxLength);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ChangedByUser)
            .WithMany()
            .HasForeignKey(x => x.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
