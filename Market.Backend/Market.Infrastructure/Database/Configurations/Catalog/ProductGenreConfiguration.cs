namespace Market.Infrastructure.Database.Configurations.Catalog;

public class ProductGenreConfiguration : IEntityTypeConfiguration<ProductGenreEntity>
{
    public void Configure(EntityTypeBuilder<ProductGenreEntity> builder)
    {
        builder.ToTable("ProductGenres");

        builder.HasKey(x => new { x.ProductId, x.GenreId });

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductGenres)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // SQL Server rejects two cascade paths into the same table, so genre deletion is restricted.
        builder.HasOne(x => x.Genre)
            .WithMany(x => x.ProductGenres)
            .HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
