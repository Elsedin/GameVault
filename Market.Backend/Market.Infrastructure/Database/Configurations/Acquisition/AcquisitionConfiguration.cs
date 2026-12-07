using Market.Domain.Entities.Acquisition;

namespace Market.Infrastructure.Database.Configurations.Acquisition;

public class AcquisitionConfiguration : IEntityTypeConfiguration<AcquisitionEntity>
{
    public void Configure(EntityTypeBuilder<AcquisitionEntity> builder)
    {
        builder.ToTable("Acquisitions");

        builder.Property(x => x.CostDeviationNote)
            .HasMaxLength(AcquisitionEntity.Constraints.CostDeviationNoteMaxLength);

        builder.HasIndex(x => x.AcquisitionRequestId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.AcquisitionRequest)
            .WithOne(x => x.Acquisition)
            .HasForeignKey<AcquisitionEntity>(x => x.AcquisitionRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RecordedByUser)
            .WithMany()
            .HasForeignKey(x => x.RecordedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
