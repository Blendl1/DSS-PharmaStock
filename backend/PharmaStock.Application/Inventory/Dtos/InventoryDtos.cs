using System.ComponentModel.DataAnnotations;
using PharmaStock.Application.Common;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Dtos;

public record StockOverviewItemDto(
    int MedicineId,
    string MedicineName,
    int CategoryId,
    string CategoryName,
    int AvailableQuantity,
    int MinimumStockLevel,
    bool IsLowStock,
    int ActiveBatchCount,
    int ExpiredQuantity,
    DateOnly? NearestExpiration,
    string? StorageLocation);

public record MedicineStockDto(
    int MedicineId,
    string MedicineName,
    string CategoryName,
    bool IsActive,
    int AvailableQuantity,
    int MinimumStockLevel,
    bool IsLowStock,
    int ExpiredQuantity,
    string? StorageLocation,
    IReadOnlyList<BatchDto> Batches);

public class InventoryQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public bool LowStockOnly { get; set; }
}

public class SetMinimumStockRequest
{
    [Range(0, 100_000)]
    public int MinimumStockLevel { get; set; }

    [StringLength(50)]
    public string? StorageLocation { get; set; }
}

public class DispenseRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a medicine.")]
    public int MedicineId { get; set; }

    [Range(1, 100_000)]
    public int Quantity { get; set; }

    [StringLength(250)]
    public string? Reason { get; set; }
}

public record DispenseResultDto(
    int MedicineId,
    string MedicineName,
    int QuantityDispensed,
    int RemainingAvailable,
    IReadOnlyList<BatchAllocationDto> Allocations);

public record BatchAllocationDto(int BatchId, string BatchNumber, DateOnly ExpirationDate, int Quantity);

public record StockMovementDto(
    int Id,
    int MedicineId,
    string MedicineName,
    int BatchId,
    string BatchNumber,
    MovementType MovementType,
    int QuantityChange,
    string? Reason,
    string PerformedBy,
    DateTime OccurredAt);

public class MovementQuery : PagedQuery
{
    public int? MedicineId { get; set; }
    public MovementType? Type { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
}
