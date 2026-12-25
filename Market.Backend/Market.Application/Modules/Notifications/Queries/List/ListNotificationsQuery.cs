namespace Market.Application.Modules.Notifications.Queries.List;

public sealed class ListNotificationsQuery : BasePagedQuery<ListNotificationsQueryDto>
{
    /// <summary>Only read or only unread notifications. Empty returns both. (optional)</summary>
    public bool? IsRead { get; init; }
}
