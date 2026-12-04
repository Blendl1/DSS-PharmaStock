using Microsoft.Extensions.Options;
using PharmaStock.Application.Common;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Inventory.Interfaces;

namespace PharmaStock.Application.Inventory.Services;

/// <summary>Implementation of the read-only inventory contract used by the Reports module.</summary>
public class InventoryReader : IInventoryReader
{
    private readonly IBatchRepository _batches;
    private readonly IInventoryRepository _inventory;
    private readonly IMedicineCatalog _medicineCatalog;
    private readonly TimeProvider _time;
    private readonly InventoryOptions _options;

    public InventoryReader(
        IBatchRepository batches,
        IInventoryRepository inventory,
        IMedicineCatalog medicineCatalog,
        TimeProvider time,
        IOptions<InventoryOptions> options)
    {
        _batches = batches;
        _inventory = inventory;
        _medicineCatalog = medicineCatalog;
        _time = time;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<StockLevelDto>> GetStockLevelsAsync(CancellationToken cancellationToken = default)
    {
        var medicines = await _medicineCatalog.GetAllAsync(includeInactive: false, cancellationToken);
        var minimums = (await _inventory.GetItemsAsync(cancellationToken)).ToDictionary(i => i.MedicineId, i => i.MinimumStockLevel);
        var totals = StockCalculator.Summarize(await _batches.GetWithStockAsync(null, cancellationToken), _time.Today());

        return medicines.Select(m =>
        {
            var t = totals.GetValueOrDefault(m.Id) ?? MedicineStockTotals.Empty(m.Id);
            var minimum = minimums.GetValueOrDefault(m.Id, _options.DefaultMinimumStockLevel);
            return new StockLevelDto(m.Id, t.AvailableQuantity, t.AvailableValue, minimum, t.AvailableQuantity < minimum, t.ExpiredQuantity, t.NearestExpiration);
        }).ToList();
    }

    public async Task<IReadOnlyList<BatchInfoDto>> GetExpiringBatchesAsync(int daysAhead, CancellationToken cancellationToken = default)
    {
        var today = _time.Today();
        var batches = await _batches.GetExpiringAsync(today, today.AddDays(daysAhead), cancellationToken);
        return batches.Select(b => b.ToInfo()).ToList();
    }

    public async Task<IReadOnlyList<BatchInfoDto>> GetExpiredBatchesAsync(CancellationToken cancellationToken = default)
    {
        var batches = await _batches.GetPastExpirationAsync(_time.Today(), cancellationToken);
        return batches.Select(b => b.ToInfo()).ToList();
    }

    public async Task<IReadOnlyList<StockMovementInfoDto>> GetMovementsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        var movements = await _inventory.GetMovementsAsync(fromUtc, toUtc, cancellationToken);
        return movements.Select(m => new StockMovementInfoDto(m.MedicineId, m.MovementType, m.QuantityChange, m.OccurredAt)).ToList();
    }
}
