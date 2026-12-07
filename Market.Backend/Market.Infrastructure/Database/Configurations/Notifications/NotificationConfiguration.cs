using Market.Domain.Entities.Notifications;

namespace Market.Infrastructure.Database.Configurations.Notifications;

public class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder.ToTable("Notifications");

        builder.Property(x => x.Title).IsRequired().HasMaxLength(NotificationEntity.Constraints.TitleMaxLength);
        builder.Property(x => x.Body).IsRequired().HasMaxLength(NotificationEntity.Constraints.BodyMaxLength);
        builder.Property(x => x.RelatedEntityType).HasMaxLength(NotificationEntity.Constraints.RelatedEntityTypeMaxLength);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
