using Market.Domain.Entities.Acquisition;

namespace Market.Infrastructure.Database.Configurations.Acquisition;

public class SupplierConfiguration : IEntityTypeConfiguration<SupplierEntity>
{
    public void Configure(EntityTypeBuilder<SupplierEntity> builder)
    {
        builder.ToTable("Suppliers");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(SupplierEntity.Constraints.NameMaxLength);
        builder.Property(x => x.ContactPerson).HasMaxLength(SupplierEntity.Constraints.ContactPersonMaxLength);
        builder.Property(x => x.Email).HasMaxLength(SupplierEntity.Constraints.EmailMaxLength);
        builder.Property(x => x.Phone).HasMaxLength(SupplierEntity.Constraints.PhoneMaxLength);
    }
}
