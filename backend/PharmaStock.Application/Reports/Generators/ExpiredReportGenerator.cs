using PharmaStock.Application.Common;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Reports;
using F = PharmaStock.Application.Reports.Dtos.ReportColumnFormat;

namespace PharmaStock.Application.Reports.Generators;

/// <summary>
/// Lists expired batches that are still on the shelf, and sums the units written off
/// as expired in the selected period.
/// </summary>
public class ExpiredReportGenerator : ReportGeneratorBase
{
    private static readonly DateTime EarliestDate = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly IMedicineCatalog _medicineCatalog;
    private readonly IInventoryReader _inventory;

    public ExpiredReportGenerator(IMedicineCatalog medicineCatalog, IInventoryReader inventory, TimeProvider time) : base(time)
    {
        _medicineCatalog = medicineCatalog;
        _inventory = inventory;
    }

    public override ReportType Type => ReportType.Expired;

    public override string Title => "Expired medicines report";

    public override async Task<ReportResult> GenerateAsync(ReportFilter filter, CancellationToken cancellationToken = default)
    {
        var today = Time.Today();
        var medicines = await _medicineCatalog.GetAllAsync(includeInactive: true, cancellationToken);
        var byId = InCategory(medicines, filter.CategoryId).ToDictionary(m => m.Id);

        var batches = (await _inventory.GetExpiredBatchesAsync(cancellationToken))
            .Where(b => byId.ContainsKey(b.MedicineId))
            .OrderBy(b => b.ExpirationDate)
            .ToList();

        var writeOffs = (await _inventory.GetMovementsAsync(filter.FromUtc ?? EarliestDate, filter.ToUtcExclusive ?? Time.UtcNow().AddDays(1), cancellationToken))
            .Where(m => m.MovementType == MovementType.ExpiredRemoval && byId.ContainsKey(m.MedicineId))
            .ToList();

        var rows = batches.Select(b => new Dictionary<string, object?>
        {
            ["medicine"] = byId[b.MedicineId].DisplayName,
            ["category"] = byId[b.MedicineId].CategoryName,
            ["batch"] = b.BatchNumber,
            ["expirationDate"] = b.ExpirationDate,
            ["daysExpired"] = today.DayNumber - b.ExpirationDate.DayNumber,
            ["quantity"] = b.QuantityOnHand,
            ["value"] = b.QuantityOnHand * b.UnitCost
        }).ToList();

        ReportColumn[] columns =
        [
            new("medicine", "Medicine"),
            new("category", "Category"),
            new("batch", "Batch"),
            new("expirationDate", "Expired on", F.Date),
            new("daysExpired", "Days expired", F.Number),
            new("quantity", "Units on shelf", F.Number),
            new("value", "Value (cost)", F.Currency)
        ];

        ReportSummaryItem[] summary =
        [
            new("Expired batches awaiting removal", Count(batches.Count)),
            new("Units awaiting removal", Count(batches.Sum(b => b.QuantityOnHand))),
            new("Value awaiting removal (cost)", Money(batches.Sum(b => b.QuantityOnHand * b.UnitCost))),
            new("Units written off in period", Count(-writeOffs.Sum(m => m.QuantityChange)))
        ];

        return Result($"Write-offs: {DescribePeriod(filter)} · {DescribeCategory(medicines, filter.CategoryId)}", columns, rows, summary);
    }
}
