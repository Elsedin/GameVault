using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Notifications;

/// <summary>
/// In-app notification with a read flag. <see cref="RelatedEntityId"/> is not a foreign key.
/// </summary>
public class NotificationEntity : BaseEntity
{
    public int UserId { get; set; }

    public MarketUserEntity? User { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public NotificationType Type { get; set; }

    public string? RelatedEntityType { get; set; }

    public int? RelatedEntityId { get; set; }

    public bool IsRead { get; set; }

    public DateTime? ReadAtUtc { get; set; }

    public static class Constraints
    {
        public const int TitleMaxLength = 200;
        public const int BodyMaxLength = 2000;
        public const int RelatedEntityTypeMaxLength = 100;
    }
}
