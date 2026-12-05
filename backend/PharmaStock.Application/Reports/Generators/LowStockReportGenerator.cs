using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Domain.Reports;
using F = PharmaStock.Application.Reports.Dtos.ReportColumnFormat;

namespace PharmaStock.Application.Reports.Generators;

public class LowStockReportGenerator : ReportGeneratorBase
{
    private readonly IMedicineCatalog _medicineCatalog;
    private readonly IInventoryReader _inventory;

    public LowStockReportGenerator(IMedicineCatalog medicineCatalog, IInventoryReader inventory, TimeProvider time) : base(time)
    {
        _medicineCatalog = medicineCatalog;
        _inventory = inventory;
    }

    public override ReportType Type => ReportType.LowStock;

    public override string Title => "Low-stock report";

    public override async Task<ReportResult> GenerateAsync(ReportFilter filter, CancellationToken cancellationToken = default)
    {
        var medicines = await _medicineCatalog.GetAllAsync(includeInactive: false, cancellationToken);
        var lowLevels = (await _inventory.GetStockLevelsAsync(cancellationToken))
            .Where(l => l.IsLowStock)
            .ToDictionary(l => l.MedicineId);

        var lines = InCategory(medicines, filter.CategoryId)
            .Where(m => lowLevels.ContainsKey(m.Id))
            .Select(m => (Medicine: m, Level: lowLevels[m.Id], Shortage: lowLevels[m.Id].MinimumStockLevel - lowLevels[m.Id].AvailableQuantity))
            .OrderByDescending(x => x.Shortage)
            .ThenBy(x => x.Medicine.DisplayName)
            .ToList();

        var rows = lines.Select(x => new Dictionary<string, object?>
        {
            ["medicine"] = x.Medicine.DisplayName,
            ["category"] = x.Medicine.CategoryName,
            ["available"] = x.Level.AvailableQuantity,
            ["minimum"] = x.Level.MinimumStockLevel,
            ["shortage"] = x.Shortage,
            ["expired"] = x.Level.ExpiredQuantity
        }).ToList();

        ReportColumn[] columns =
        [
            new("medicine", "Medicine"),
            new("category", "Category"),
            new("available", "Available", F.Number),
            new("minimum", "Minimum", F.Number),
            new("shortage", "Shortage", F.Number),
            new("expired", "Expired units", F.Number)
        ];

        ReportSummaryItem[] summary =
        [
            new("Medicines below minimum", Count(lines.Count)),
            new("Out of stock", Count(lines.Count(x => x.Level.AvailableQuantity == 0))),
            new("Total units needed", Count(lines.Sum(x => x.Shortage)))
        ];

        return Result(DescribeCategory(medicines, filter.CategoryId), columns, rows, summary);
    }
}
