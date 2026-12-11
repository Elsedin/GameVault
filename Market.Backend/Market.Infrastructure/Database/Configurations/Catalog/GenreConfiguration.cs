namespace Market.Infrastructure.Database.Configurations.Catalog;

public class GenreConfiguration : IEntityTypeConfiguration<GenreEntity>
{
    public void Configure(EntityTypeBuilder<GenreEntity> builder)
    {
        builder.ToTable("Genres");

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(GenreEntity.Constraints.NameMaxLength);

        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
