using Microsoft.Extensions.Options;
using PharmaStock.Application.Common;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Inventory.Events;
using PharmaStock.Application.Inventory.Interfaces;

namespace PharmaStock.Application.Inventory.Services;

/// <summary>
/// Compares available stock with each medicine's minimum level and raises
/// <see cref="LowStockDetectedEvent"/> when stock is too low.
/// </summary>
public class LowStockMonitor
{
    private readonly IBatchRepository _batches;
    private readonly IInventoryRepository _inventory;
    private readonly IMedicineCatalog _medicineCatalog;
    private readonly IInventoryEventPublisher _events;
    private readonly TimeProvider _time;
    private readonly InventoryOptions _options;

    public LowStockMonitor(
        IBatchRepository batches,
        IInventoryRepository inventory,
        IMedicineCatalog medicineCatalog,
        IInventoryEventPublisher events,
        TimeProvider time,
        IOptions<InventoryOptions> options)
    {
        _batches = batches;
        _inventory = inventory;
        _medicineCatalog = medicineCatalog;
        _events = events;
        _time = time;
        _options = options.Value;
    }

    public async Task<bool> CheckMedicineAsync(int medicineId, CancellationToken cancellationToken = default)
    {
        var medicine = await _medicineCatalog.GetByIdAsync(medicineId, cancellationToken);
        if (medicine is null || !medicine.IsActive)
            return false;

        var item = await _inventory.GetItemAsync(medicineId, cancellationToken);
        var minimum = item?.MinimumStockLevel ?? _options.DefaultMinimumStockLevel;
        var totals = StockCalculator.Summarize(medicineId, await _batches.GetWithStockAsync(medicineId, cancellationToken), _time.Today());

        if (totals.AvailableQuantity >= minimum)
            return false;

        await _events.PublishAsync(new LowStockDetectedEvent(medicineId, medicine.DisplayName, totals.AvailableQuantity, minimum), cancellationToken);
        return true;
    }

    public async Task<int> CheckAllAsync(CancellationToken cancellationToken = default)
    {
        var medicines = await _medicineCatalog.GetAllAsync(includeInactive: false, cancellationToken);
        var minimums = (await _inventory.GetItemsAsync(cancellationToken)).ToDictionary(i => i.MedicineId, i => i.MinimumStockLevel);
        var totals = StockCalculator.Summarize(await _batches.GetWithStockAsync(null, cancellationToken), _time.Today());

        var lowCount = 0;
        foreach (var medicine in medicines)
        {
            var minimum = minimums.GetValueOrDefault(medicine.Id, _options.DefaultMinimumStockLevel);
            var available = totals.TryGetValue(medicine.Id, out var t) ? t.AvailableQuantity : 0;
            if (available >= minimum)
                continue;

            lowCount++;
            await _events.PublishAsync(new LowStockDetectedEvent(medicine.Id, medicine.DisplayName, available, minimum), cancellationToken);
        }

        return lowCount;
    }
}
