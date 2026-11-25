using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Dtos;

public record NotificationDto(
    int Id,
    NotificationType Type,
    NotificationSeverity Severity,
    string Title,
    string Message,
    int? MedicineId,
    int? BatchId,
    bool IsRead,
    DateTime CreatedAt);
