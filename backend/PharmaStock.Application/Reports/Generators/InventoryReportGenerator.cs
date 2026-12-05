using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Domain.Reports;
using F = PharmaStock.Application.Reports.Dtos.ReportColumnFormat;

namespace PharmaStock.Application.Reports.Generators;

public class InventoryReportGenerator : ReportGeneratorBase
{
    private readonly IMedicineCatalog _medicineCatalog;
    private readonly IInventoryReader _inventory;

    public InventoryReportGenerator(IMedicineCatalog medicineCatalog, IInventoryReader inventory, TimeProvider time) : base(time)
    {
        _medicineCatalog = medicineCatalog;
        _inventory = inventory;
    }

    public override ReportType Type => ReportType.Inventory;

    public override string Title => "General inventory report";

    public override async Task<ReportResult> GenerateAsync(ReportFilter filter, CancellationToken cancellationToken = default)
    {
        var medicines = await _medicineCatalog.GetAllAsync(includeInactive: false, cancellationToken);
        var levels = (await _inventory.GetStockLevelsAsync(cancellationToken)).ToDictionary(l => l.MedicineId);

        var lines = InCategory(medicines, filter.CategoryId)
            .Where(m => levels.ContainsKey(m.Id))
            .Select(m => (Medicine: m, Level: levels[m.Id]))
            .OrderBy(x => x.Medicine.CategoryName)
            .ThenBy(x => x.Medicine.DisplayName)
            .ToList();

        var rows = lines.Select(x => new Dictionary<string, object?>
        {
            ["medicine"] = x.Medicine.DisplayName,
            ["category"] = x.Medicine.CategoryName,
            ["available"] = x.Level.AvailableQuantity,
            ["minimum"] = x.Level.MinimumStockLevel,
            ["status"] = x.Level.IsLowStock ? (x.Level.AvailableQuantity == 0 ? "Out of stock" : "Low") : "OK",
            ["expired"] = x.Level.ExpiredQuantity,
            ["nearestExpiration"] = x.Level.NearestExpiration,
            ["value"] = x.Level.AvailableValue
        }).ToList();

        ReportColumn[] columns =
        [
            new("medicine", "Medicine"),
            new("category", "Category"),
            new("available", "Available", F.Number),
            new("minimum", "Minimum", F.Number),
            new("status", "Status"),
            new("expired", "Expired units", F.Number),
            new("nearestExpiration", "Nearest expiration", F.Date),
            new("value", "Stock value", F.Currency)
        ];

        ReportSummaryItem[] summary =
        [
            new("Medicines", Count(lines.Count)),
            new("Units available", Count(lines.Sum(x => x.Level.AvailableQuantity))),
            new("Stock value (cost)", Money(lines.Sum(x => x.Level.AvailableValue))),
            new("Below minimum", Count(lines.Count(x => x.Level.IsLowStock)))
        ];

        return Result(DescribeCategory(medicines, filter.CategoryId), columns, rows, summary);
    }
}
