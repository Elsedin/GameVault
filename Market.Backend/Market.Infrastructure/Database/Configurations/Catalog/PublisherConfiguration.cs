namespace Market.Infrastructure.Database.Configurations.Catalog;

public class PublisherConfiguration : IEntityTypeConfiguration<PublisherEntity>
{
    public void Configure(EntityTypeBuilder<PublisherEntity> builder)
    {
        builder.ToTable("Publishers");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(PublisherEntity.Constraints.NameMaxLength);
        builder.Property(x => x.Country).HasMaxLength(PublisherEntity.Constraints.CountryMaxLength);
        builder.Property(x => x.Website).HasMaxLength(PublisherEntity.Constraints.WebsiteMaxLength);
        builder.Property(x => x.ContactEmail).HasMaxLength(PublisherEntity.Constraints.ContactEmailMaxLength);
    }
}
