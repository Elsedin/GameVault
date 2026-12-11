using Market.Domain.Entities.Acquisition;

namespace Market.Infrastructure.Database.Configurations.Acquisition;

public class DigitalLicenseConfiguration : IEntityTypeConfiguration<DigitalLicenseEntity>
{
    public void Configure(EntityTypeBuilder<DigitalLicenseEntity> builder)
    {
        builder.ToTable("DigitalLicenses");

        builder.Property(x => x.LicenseKey).IsRequired().HasMaxLength(DigitalLicenseEntity.Constraints.LicenseKeyMaxLength);
        builder.Property(x => x.DownloadToken).HasMaxLength(DigitalLicenseEntity.Constraints.DownloadTokenMaxLength);

        builder.HasIndex(x => x.LicenseKey)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Acquisition)
            .WithMany(x => x.Licenses)
            .HasForeignKey(x => x.AcquisitionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
