using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Interfaces;

namespace PharmaStock.Application.Inventory.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notifications;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(INotificationRepository notifications, IUnitOfWork unitOfWork)
    {
        _notifications = notifications;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetAsync(bool unreadOnly, int take, CancellationToken cancellationToken = default)
    {
        var notifications = await _notifications.GetRecentAsync(unreadOnly, Math.Clamp(take, 1, 200), cancellationToken);
        return notifications.Select(n => n.ToDto()).ToList();
    }

    public Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default) =>
        _notifications.CountUnreadAsync(cancellationToken);

    public async Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var notification = await _notifications.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Notification", id);
        if (notification.IsRead)
            return;

        notification.IsRead = true;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> MarkAllAsReadAsync(CancellationToken cancellationToken = default)
    {
        var unread = await _notifications.GetUnreadAsync(cancellationToken);
        foreach (var notification in unread)
            notification.IsRead = true;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return unread.Count;
    }
}
