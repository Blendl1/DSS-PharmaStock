using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory;

internal record MedicineStockTotals(
    int MedicineId,
    int AvailableQuantity,
    decimal AvailableValue,
    int ExpiredQuantity,
    int ActiveBatchCount,
    DateOnly? NearestExpiration)
{
    public static MedicineStockTotals Empty(int medicineId) => new(medicineId, 0, 0, 0, 0, null);
}

/// <summary>
/// The single place where "available stock" is calculated from batches. Only active,
/// unexpired batches count; expired units are reported separately.
/// </summary>
internal static class StockCalculator
{
    public static Dictionary<int, MedicineStockTotals> Summarize(IEnumerable<Batch> batches, DateOnly today) =>
        batches
            .GroupBy(b => b.MedicineId)
            .ToDictionary(g => g.Key, g => Summarize(g.Key, g, today));

    public static MedicineStockTotals Summarize(int medicineId, IEnumerable<Batch> batches, DateOnly today)
    {
        var list = batches.ToList();
        var available = list.Where(b => b.IsAvailableOn(today)).ToList();
        var expired = list.Where(b => b.QuantityOnHand > 0
                                      && (b.Status == BatchStatus.Expired || (b.Status == BatchStatus.Active && b.IsExpiredOn(today))));

        return new MedicineStockTotals(
            medicineId,
            available.Sum(b => b.QuantityOnHand),
            available.Sum(b => b.QuantityOnHand * b.UnitCost),
            expired.Sum(b => b.QuantityOnHand),
            available.Count,
            available.Count == 0 ? null : available.Min(b => b.ExpirationDate));
    }

    /// <summary>First-expired-first-out order for dispensing.</summary>
    public static IEnumerable<Batch> InDispensingOrder(IEnumerable<Batch> batches, DateOnly today) =>
        batches
            .Where(b => b.IsAvailableOn(today))
            .OrderBy(b => b.ExpirationDate)
            .ThenBy(b => b.ReceivedDate)
            .ThenBy(b => b.Id);
}
