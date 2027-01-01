namespace Market.Infrastructure.Database.Configurations.Catalog;

public class ProductReviewConfiguration : IEntityTypeConfiguration<ProductReviewEntity>
{
    public void Configure(EntityTypeBuilder<ProductReviewEntity> builder)
    {
        builder.ToTable("ProductReviews");

        builder.Property(x => x.Rating).IsRequired();
        builder.Property(x => x.Comment)
            .IsRequired()
            .HasMaxLength(ProductReviewEntity.Constraints.CommentMaxLength);

        builder.HasIndex(x => new { x.UserId, x.ProductId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.ProductId);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
