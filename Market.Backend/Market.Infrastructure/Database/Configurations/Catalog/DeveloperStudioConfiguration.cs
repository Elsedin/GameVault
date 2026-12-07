namespace Market.Infrastructure.Database.Configurations.Catalog;

public class DeveloperStudioConfiguration : IEntityTypeConfiguration<DeveloperStudioEntity>
{
    public void Configure(EntityTypeBuilder<DeveloperStudioEntity> builder)
    {
        builder.ToTable("DeveloperStudios");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(DeveloperStudioEntity.Constraints.NameMaxLength);
        builder.Property(x => x.Country).HasMaxLength(DeveloperStudioEntity.Constraints.CountryMaxLength);
        builder.Property(x => x.Website).HasMaxLength(DeveloperStudioEntity.Constraints.WebsiteMaxLength);
    }
}
