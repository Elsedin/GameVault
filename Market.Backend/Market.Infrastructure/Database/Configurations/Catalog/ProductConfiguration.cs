namespace Market.Infrastructure.Database.Configurations.Catelog;

public class ProductConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        builder
            .ToTable("Products");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ProductEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.Description)
            .HasMaxLength(ProductEntity.Constraints.DescriptionMaxLength);

        builder
            .Property(x => x.PriceBam)
            .HasPrecision(18, 2);

        builder
            .Property(x => x.CoverImagePath)
            .HasMaxLength(ProductEntity.Constraints.CoverImagePathMaxLength);

        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.Publisher)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.DeveloperStudio)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.DeveloperStudioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
