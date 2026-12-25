namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQueryDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Body { get; init; }
    public required NotificationType Type { get; init; }
    public required string? RelatedEntityType { get; init; }
    public required int? RelatedEntityId { get; init; }
    public required bool IsRead { get; init; }
    public required DateTime? ReadAtUtc { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
