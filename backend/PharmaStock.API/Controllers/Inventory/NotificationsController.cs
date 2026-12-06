using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Interfaces;

namespace PharmaStock.API.Controllers.Inventory;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notifications;

    public NotificationsController(INotificationService notifications)
    {
        _notifications = notifications;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotificationDto>>> Get(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default) =>
        Ok(await _notifications.GetAsync(unreadOnly, take, cancellationToken));

    [HttpGet("unread-count")]
    public async Task<ActionResult<object>> GetUnreadCount(CancellationToken cancellationToken) =>
        Ok(new { count = await _notifications.GetUnreadCountAsync(cancellationToken) });

    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
    {
        await _notifications.MarkAsReadAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("read-all")]
    public async Task<ActionResult<object>> MarkAllAsRead(CancellationToken cancellationToken) =>
        Ok(new { updated = await _notifications.MarkAllAsReadAsync(cancellationToken) });
}
