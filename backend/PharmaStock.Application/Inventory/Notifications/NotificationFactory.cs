using PharmaStock.Application.Inventory.Events;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Notifications;

/// <summary>
/// Factory that builds the right kind of notification (type, severity, wording) for an
/// inventory event, so observers do not need to know these rules.
/// </summary>
public class NotificationFactory
{
    public const int UrgentExpirationDays = 7;

    public Notification Create(InventoryEvent inventoryEvent, DateTime createdAtUtc) => inventoryEvent switch
    {
        LowStockDetectedEvent e => CreateLowStock(e, createdAtUtc),
        BatchExpiringSoonEvent e => CreateExpiringSoon(e, createdAtUtc),
        BatchExpiredEvent e => CreateExpired(e, createdAtUtc),
        _ => throw new ArgumentException($"No notification is defined for {inventoryEvent.GetType().Name}.", nameof(inventoryEvent))
    };

    private static Notification CreateLowStock(LowStockDetectedEvent e, DateTime createdAt) => new()
    {
        Type = NotificationType.LowStock,
        Severity = e.AvailableQuantity == 0 ? NotificationSeverity.Critical : NotificationSeverity.Warning,
        Title = e.AvailableQuantity == 0 ? $"{e.MedicineName} is out of stock" : $"Low stock: {e.MedicineName}",
        Message = $"{e.AvailableQuantity} units available, minimum is {e.MinimumStockLevel}. Consider ordering a new supply.",
        MedicineId = e.MedicineId,
        CreatedAt = createdAt
    };

    private static Notification CreateExpiringSoon(BatchExpiringSoonEvent e, DateTime createdAt) => new()
    {
        Type = NotificationType.ExpiringSoon,
        Severity = e.DaysLeft <= UrgentExpirationDays ? NotificationSeverity.Warning : NotificationSeverity.Info,
        Title = $"Batch {e.BatchNumber} expires in {e.DaysLeft} day(s)",
        Message = $"{e.Quantity} units of {e.MedicineName} expire on {e.ExpirationDate:yyyy-MM-dd}.",
        MedicineId = e.MedicineId,
        BatchId = e.BatchId,
        CreatedAt = createdAt
    };

    private static Notification CreateExpired(BatchExpiredEvent e, DateTime createdAt) => new()
    {
        Type = NotificationType.Expired,
        Severity = NotificationSeverity.Critical,
        Title = $"Batch {e.BatchNumber} has expired",
        Message = $"{e.Quantity} units of {e.MedicineName} expired on {e.ExpirationDate:yyyy-MM-dd} and must be removed from the shelf.",
        MedicineId = e.MedicineId,
        BatchId = e.BatchId,
        CreatedAt = createdAt
    };
}
