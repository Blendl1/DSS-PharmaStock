using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Infrastructure.Persistence.Repositories.Inventory;

public class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _db;

    public NotificationRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Notification>> GetRecentAsync(bool unreadOnly, int take, CancellationToken cancellationToken = default) =>
        await _db.Set<Notification>()
            .AsNoTracking()
            .Where(n => !unreadOnly || !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Notification>> GetUnreadAsync(CancellationToken cancellationToken = default) =>
        await _db.Set<Notification>().Where(n => !n.IsRead).ToListAsync(cancellationToken);

    public Task<Notification?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Set<Notification>().FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

    public Task<int> CountUnreadAsync(CancellationToken cancellationToken = default) =>
        _db.Set<Notification>().CountAsync(n => !n.IsRead, cancellationToken);

    public Task<bool> HasUnreadAsync(NotificationType type, int? medicineId, int? batchId, CancellationToken cancellationToken = default) =>
        _db.Set<Notification>().AnyAsync(n =>
            !n.IsRead && n.Type == type && n.MedicineId == medicineId && n.BatchId == batchId, cancellationToken);

    public async Task AddAsync(Notification notification, CancellationToken cancellationToken = default) =>
        await _db.Set<Notification>().AddAsync(notification, cancellationToken);
}
