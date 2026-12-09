using PharmaStock.Application.Common;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Contracts.Supplies;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Application.Reports.Interfaces;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Application.Reports.Services;

public class StatisticsService : IStatisticsService
{
    public const int DashboardExpirationWindowDays = 30;
    private const int DashboardListSize = 5;

    private readonly IMedicineCatalog _medicineCatalog;
    private readonly IInventoryReader _inventory;
    private readonly ISupplyReader _supplies;
    private readonly TimeProvider _time;

    public StatisticsService(IMedicineCatalog medicineCatalog, IInventoryReader inventory, ISupplyReader supplies, TimeProvider time)
    {
        _medicineCatalog = medicineCatalog;
        _inventory = inventory;
        _supplies = supplies;
        _time = time;
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var today = _time.Today();
        var medicines = (await _medicineCatalog.GetAllAsync(includeInactive: true, cancellationToken)).ToDictionary(m => m.Id);
        var levels = await _inventory.GetStockLevelsAsync(cancellationToken);
        var expiring = await _inventory.GetExpiringBatchesAsync(DashboardExpirationWindowDays, cancellationToken);
        var expired = await _inventory.GetExpiredBatchesAsync(cancellationToken);
        var recent = await _supplies.GetRecentSuppliesAsync(DashboardListSize, cancellationToken);
        var pending = (await _supplies.GetSuppliesAsync(null, null, null, cancellationToken)).Count(s => s.Status == SupplyStatus.Ordered);

        string Name(int id) => medicines.TryGetValue(id, out var m) ? m.DisplayName : $"Medicine #{id}";

        var lowStock = levels.Where(l => l.IsLowStock).ToList();

        return new DashboardDto(
            TotalMedicines: medicines.Values.Count(m => m.IsActive),
            TotalAvailableStock: levels.Sum(l => l.AvailableQuantity),
            TotalStockValue: levels.Sum(l => l.AvailableValue),
            LowStockCount: lowStock.Count,
            ExpiringSoonCount: expiring.Count,
            ExpiredBatchCount: expired.Count,
            PendingSupplies: pending,
            ExpirationWarningDays: DashboardExpirationWindowDays,
            RecentSupplies: recent
                .Select(s => new RecentSupplyDto(s.SupplyId, s.ReferenceNumber, s.SupplierName, s.Status, s.ReceivedDate ?? s.OrderDate, s.Items.Count, s.TotalCost))
                .ToList(),
            LowStockItems: lowStock
                .OrderBy(l => l.AvailableQuantity - l.MinimumStockLevel)
                .Take(DashboardListSize)
                .Select(l => new LowStockItemDto(l.MedicineId, Name(l.MedicineId), l.AvailableQuantity, l.MinimumStockLevel))
                .ToList(),
            ExpiringItems: expiring
                .OrderBy(b => b.ExpirationDate)
                .Take(DashboardListSize)
                .Select(b => new ExpiringBatchItemDto(b.BatchId, b.MedicineId, Name(b.MedicineId), b.BatchNumber, b.ExpirationDate,
                    b.ExpirationDate.DayNumber - today.DayNumber, b.QuantityOnHand))
                .ToList());
    }

    public async Task<IReadOnlyList<PeriodStatisticsDto>> GetMonthlyAsync(int year, CancellationToken cancellationToken = default)
    {
        var from = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddYears(1);

        var received = await GetReceivedSuppliesAsync(from, to, cancellationToken);
        var movements = await _inventory.GetMovementsAsync(from, to, cancellationToken);

        return Enumerable.Range(1, 12)
            .Select(month => Summarize(
                month,
                received.Where(s => s.ReceivedDate!.Value.Month == month),
                movements.Where(m => m.OccurredAt.Month == month)))
            .ToList();
    }

    public async Task<IReadOnlyList<PeriodStatisticsDto>> GetYearlyAsync(CancellationToken cancellationToken = default)
    {
        var received = await GetReceivedSuppliesAsync(null, null, cancellationToken);
        var movements = await _inventory.GetMovementsAsync(new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), _time.UtcNow().AddDays(1), cancellationToken);

        var currentYear = _time.Today().Year;
        var firstYear = received.Select(s => s.ReceivedDate!.Value.Year)
            .Concat(movements.Select(m => m.OccurredAt.Year))
            .DefaultIfEmpty(currentYear)
            .Min();

        return Enumerable.Range(firstYear, currentYear - firstYear + 1)
            .Select(year => Summarize(
                year,
                received.Where(s => s.ReceivedDate!.Value.Year == year),
                movements.Where(m => m.OccurredAt.Year == year)))
            .ToList();
    }

    public async Task<IReadOnlyList<CategoryStockDto>> GetStockByCategoryAsync(CancellationToken cancellationToken = default)
    {
        var medicines = await _medicineCatalog.GetAllAsync(includeInactive: false, cancellationToken);
        var levels = (await _inventory.GetStockLevelsAsync(cancellationToken)).ToDictionary(l => l.MedicineId);

        return medicines
            .GroupBy(m => (m.CategoryId, m.CategoryName))
            .Select(g => new CategoryStockDto(
                g.Key.CategoryId,
                g.Key.CategoryName,
                g.Count(),
                g.Sum(m => levels.GetValueOrDefault(m.Id)?.AvailableQuantity ?? 0),
                g.Sum(m => levels.GetValueOrDefault(m.Id)?.AvailableValue ?? 0)))
            .OrderByDescending(c => c.Units)
            .ToList();
    }

    private async Task<List<SupplyInfoDto>> GetReceivedSuppliesAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken) =>
        (await _supplies.GetSuppliesAsync(from, to, null, cancellationToken))
            .Where(s => s.Status == SupplyStatus.Received && s.ReceivedDate is not null)
            .ToList();

    private static PeriodStatisticsDto Summarize(int period, IEnumerable<SupplyInfoDto> received, IEnumerable<StockMovementInfoDto> movements)
    {
        var supplies = received.ToList();
        var moves = movements.ToList();

        return new PeriodStatisticsDto(
            period,
            supplies.Count,
            supplies.Sum(s => s.TotalQuantity),
            supplies.Sum(s => s.TotalCost),
            -moves.Where(m => m.MovementType == MovementType.Dispense).Sum(m => m.QuantityChange),
            -moves.Where(m => m.MovementType == MovementType.ExpiredRemoval).Sum(m => m.QuantityChange));
    }
}
