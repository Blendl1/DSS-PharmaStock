using PharmaStock.Application.Common;
using PharmaStock.Application.Inventory.Dtos;

namespace PharmaStock.Application.Inventory.Interfaces;

public interface IInventoryService
{
    Task<IReadOnlyList<StockOverviewItemDto>> GetOverviewAsync(InventoryQuery query, CancellationToken cancellationToken = default);

    Task<MedicineStockDto> GetMedicineStockAsync(int medicineId, CancellationToken cancellationToken = default);

    Task<MedicineStockDto> SetMinimumStockAsync(int medicineId, SetMinimumStockRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BatchDto>> GetBatchesAsync(BatchQuery query, CancellationToken cancellationToken = default);

    Task<BatchDto> GetBatchAsync(int batchId, CancellationToken cancellationToken = default);

    Task<BatchDto> AddBatchAsync(CreateBatchRequest request, CancellationToken cancellationToken = default);

    Task<BatchDto> AdjustBatchAsync(int batchId, AdjustBatchRequest request, CancellationToken cancellationToken = default);

    Task<DispenseResultDto> DispenseAsync(DispenseRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<StockMovementDto>> GetMovementsAsync(MovementQuery query, CancellationToken cancellationToken = default);
}
