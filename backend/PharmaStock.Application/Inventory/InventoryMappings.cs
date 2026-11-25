using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory;

internal static class InventoryMappings
{
    public static BatchDto ToDto(this Batch b, string medicineName, DateOnly today) => new(
        b.Id,
        b.MedicineId,
        medicineName,
        b.BatchNumber,
        b.ExpirationDate,
        b.QuantityReceived,
        b.QuantityOnHand,
        b.UnitCost,
        b.ReceivedDate,
        b.Status,
        b.DaysUntilExpiration(today),
        b.IsAvailableOn(today),
        b.IsExpiredOn(today),
        b.SupplyItemId);

    public static BatchInfoDto ToInfo(this Batch b) => new(
        b.Id, b.MedicineId, b.BatchNumber, b.ExpirationDate, b.QuantityOnHand, b.UnitCost, b.Status, b.ReceivedDate);

    public static NotificationDto ToDto(this Notification n) => new(
        n.Id, n.Type, n.Severity, n.Title, n.Message, n.MedicineId, n.BatchId, n.IsRead, n.CreatedAt);

    public static string NameOf(this IReadOnlyDictionary<int, MedicineSummaryDto> medicines, int medicineId) =>
        medicines.TryGetValue(medicineId, out var m) ? m.DisplayName : $"Medicine #{medicineId}";
}
