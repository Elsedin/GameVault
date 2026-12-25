using Market.Application.Modules.Notifications.Commands.MarkRead;
using Market.Application.Modules.Notifications.Commands.MarkUnread;
using Market.Application.Modules.Notifications.Queries.List;
using Market.Application.Modules.Notifications.Queries.UnreadCount;

namespace Market.API.Controllers;

/// <summary>
/// In-app notifications for the logged-in user. List, unread count, mark read or unread.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public class NotificationsController(ISender sender) : ControllerBase
{
    [HttpGet("unread-count")]
    public async Task<GetUnreadNotificationCountQueryDto> UnreadCount(CancellationToken ct)
    {
        return await sender.Send(new GetUnreadNotificationCountQuery(), ct);
    }

    [HttpGet]
    public async Task<PageResult<ListNotificationsQueryDto>> List(
        [FromQuery] ListNotificationsQuery query,
        CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpPut("{id:int}/read")]
    public async Task MarkRead(int id, CancellationToken ct)
    {
        await sender.Send(new MarkNotificationReadCommand { Id = id }, ct);
    }

    [HttpPut("{id:int}/unread")]
    public async Task MarkUnread(int id, CancellationToken ct)
    {
        await sender.Send(new MarkNotificationUnreadCommand { Id = id }, ct);
    }
}
