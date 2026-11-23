namespace PharmaStock.Domain.Inventory;

public enum NotificationType
{
    LowStock,
    ExpiringSoon,
    Expired
}

public enum NotificationSeverity
{
    Info,
    Warning,
    Critical
}

public class Notification
{
    public int Id { get; set; }
    public NotificationType Type { get; set; }
    public NotificationSeverity Severity { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public int? MedicineId { get; set; }

    public int? BatchId { get; set; }
    public Batch? Batch { get; set; }

    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
