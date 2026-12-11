using Market.Domain.Entities.Acquisition;

namespace Market.Infrastructure.Database.Configurations.Acquisition;

public class AcquisitionRequestConfiguration : IEntityTypeConfiguration<AcquisitionRequestEntity>
{
    public void Configure(EntityTypeBuilder<AcquisitionRequestEntity> builder)
    {
        builder.ToTable("AcquisitionRequests");

        builder.Property(x => x.RequestNumber).IsRequired().HasMaxLength(AcquisitionRequestEntity.Constraints.RequestNumberMaxLength);
        builder.Property(x => x.ProposedProductName).IsRequired().HasMaxLength(AcquisitionRequestEntity.Constraints.ProposedProductNameMaxLength);
        builder.Property(x => x.Description).HasMaxLength(AcquisitionRequestEntity.Constraints.DescriptionMaxLength);
        builder.Property(x => x.DecisionComment).HasMaxLength(AcquisitionRequestEntity.Constraints.DecisionCommentMaxLength);

        builder.HasIndex(x => x.RequestNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.DecisionByUser)
            .WithMany()
            .HasForeignKey(x => x.DecisionByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Publisher)
            .WithMany()
            .HasForeignKey(x => x.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.DeveloperStudio)
            .WithMany()
            .HasForeignKey(x => x.DeveloperStudioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
