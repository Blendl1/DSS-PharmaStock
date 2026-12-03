using PharmaStock.Application.Inventory.Dtos;

namespace PharmaStock.Application.Inventory.Interfaces;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetAsync(bool unreadOnly, int take, CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default);

    Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default);

    Task<int> MarkAllAsReadAsync(CancellationToken cancellationToken = default);
}
