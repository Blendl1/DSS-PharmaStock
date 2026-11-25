using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Interfaces;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetItemAsync(int medicineId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryItem>> GetItemsAsync(CancellationToken cancellationToken = default);

    Task AddItemAsync(InventoryItem item, CancellationToken cancellationToken = default);

    Task AddMovementAsync(StockMovement movement, CancellationToken cancellationToken = default);

    /// <summary>Results include the batch, newest first.</summary>
    Task<(IReadOnlyList<StockMovement> Items, int TotalCount)> SearchMovementsAsync(MovementQuery query, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StockMovement>> GetMovementsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
}
