using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Contracts.Inventory;

/// <summary>
/// Read-only view of stock, provided by the Inventory module for the Reports module.
/// </summary>
public interface IInventoryReader
{
    Task<IReadOnlyList<StockLevelDto>> GetStockLevelsAsync(CancellationToken cancellationToken = default);

    /// <summary>Available batches that expire between today and today + daysAhead.</summary>
    Task<IReadOnlyList<BatchInfoDto>> GetExpiringBatchesAsync(int daysAhead, CancellationToken cancellationToken = default);

    /// <summary>Batches past their expiration date that still have units on the shelf.</summary>
    Task<IReadOnlyList<BatchInfoDto>> GetExpiredBatchesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StockMovementInfoDto>> GetMovementsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
}

public record StockLevelDto(
    int MedicineId,
    int AvailableQuantity,
    decimal AvailableValue,
    int MinimumStockLevel,
    bool IsLowStock,
    int ExpiredQuantity,
    DateOnly? NearestExpiration);

public record BatchInfoDto(
    int BatchId,
    int MedicineId,
    string BatchNumber,
    DateOnly ExpirationDate,
    int QuantityOnHand,
    decimal UnitCost,
    BatchStatus Status,
    DateTime ReceivedDate);

public record StockMovementInfoDto(int MedicineId, MovementType MovementType, int QuantityChange, DateTime OccurredAt);
