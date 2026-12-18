using PharmaStock.Application.Common;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Domain.Reports;
using F = PharmaStock.Application.Reports.Dtos.ReportColumnFormat;

namespace PharmaStock.Application.Reports.Generators;

public class ExpirationWarningReportGenerator : ReportGeneratorBase
{
    private readonly IMedicineCatalog _medicineCatalog;
    private readonly IInventoryReader _inventory;

    public ExpirationWarningReportGenerator(IMedicineCatalog medicineCatalog, IInventoryReader inventory, TimeProvider time) : base(time)
    {
        _medicineCatalog = medicineCatalog;
        _inventory = inventory;
    }

    public override ReportType Type => ReportType.ExpirationWarning;

    public override string Title => "Expiration warning report";

    public override async Task<ReportResult> GenerateAsync(ReportFilter filter, CancellationToken cancellationToken = default)
    {
        var today = Time.Today();
        var medicines = await _medicineCatalog.GetAllAsync(includeInactive: true, cancellationToken);
        var byId = InCategory(medicines, filter.CategoryId).ToDictionary(m => m.Id);
        var batches = await _inventory.GetExpiringBatchesAsync(filter.DaysAhead, cancellationToken);

        var lines = batches
            .Where(b => byId.ContainsKey(b.MedicineId))
            .OrderBy(b => b.ExpirationDate)
            .ToList();

        var rows = lines.Select(b => new Dictionary<string, object?>
        {
            ["medicine"] = byId[b.MedicineId].DisplayName,
            ["category"] = byId[b.MedicineId].CategoryName,
            ["batch"] = b.BatchNumber,
            ["expirationDate"] = b.ExpirationDate,
            ["daysLeft"] = b.ExpirationDate.DayNumber - today.DayNumber,
            ["quantity"] = b.QuantityOnHand,
            ["value"] = b.QuantityOnHand * b.UnitCost
        }).ToList();

        ReportColumn[] columns =
        [
            new("medicine", "Medicine"),
            new("category", "Category"),
            new("batch", "Batch"),
            new("expirationDate", "Expires", F.Date),
            new("daysLeft", "Days left", F.Number),
            new("quantity", "Units", F.Number),
            new("value", "Value at risk", F.Currency)
        ];

        ReportSummaryItem[] summary =
        [
            new("Batches", Count(lines.Count)),
            new("Units", Count(lines.Sum(b => b.QuantityOnHand))),
            new("Value at risk (cost)", Money(lines.Sum(b => b.QuantityOnHand * b.UnitCost)))
        ];

        return Result($"Next {filter.DaysAhead} days · {DescribeCategory(medicines, filter.CategoryId)}", columns, rows, summary);
    }
}
