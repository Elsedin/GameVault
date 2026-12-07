using Market.Domain.Entities.Acquisition;

namespace Market.Infrastructure.Database.Configurations.Acquisition;

public class AcquisitionRequestItemConfiguration : IEntityTypeConfiguration<AcquisitionRequestItemEntity>
{
    public void Configure(EntityTypeBuilder<AcquisitionRequestItemEntity> builder)
    {
        builder.ToTable("AcquisitionRequestItems");

        builder.Property(x => x.Title).IsRequired().HasMaxLength(AcquisitionRequestItemEntity.Constraints.TitleMaxLength);

        builder.HasOne(x => x.AcquisitionRequest)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.AcquisitionRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
