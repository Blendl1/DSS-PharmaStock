namespace PharmaStock.Application.Inventory.Events;

/// <summary>Base type for everything the inventory module announces to its observers.</summary>
public abstract record InventoryEvent;

public record LowStockDetectedEvent(
    int MedicineId,
    string MedicineName,
    int AvailableQuantity,
    int MinimumStockLevel) : InventoryEvent;

public record BatchExpiringSoonEvent(
    int BatchId,
    int MedicineId,
    string MedicineName,
    string BatchNumber,
    DateOnly ExpirationDate,
    int DaysLeft,
    int Quantity) : InventoryEvent;

public record BatchExpiredEvent(
    int BatchId,
    int MedicineId,
    string MedicineName,
    string BatchNumber,
    DateOnly ExpirationDate,
    int Quantity) : InventoryEvent;
