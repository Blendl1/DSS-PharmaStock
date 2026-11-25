using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Interfaces;

public interface INotificationRepository
{
    Task<IReadOnlyList<Notification>> GetRecentAsync(bool unreadOnly, int take, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Notification>> GetUnreadAsync(CancellationToken cancellationToken = default);

    Task<Notification?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> CountUnreadAsync(CancellationToken cancellationToken = default);

    Task<bool> HasUnreadAsync(NotificationType type, int? medicineId, int? batchId, CancellationToken cancellationToken = default);

    Task AddAsync(Notification notification, CancellationToken cancellationToken = default);
}
