using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Contracts.Supplies;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Domain.Reports;
using PharmaStock.Domain.Supplies;
using F = PharmaStock.Application.Reports.Dtos.ReportColumnFormat;

namespace PharmaStock.Application.Reports.Generators;

public class SupplyReportGenerator : ReportGeneratorBase
{
    private readonly ISupplyReader _supplies;
    private readonly IMedicineCatalog _medicineCatalog;

    public SupplyReportGenerator(ISupplyReader supplies, IMedicineCatalog medicineCatalog, TimeProvider time) : base(time)
    {
        _supplies = supplies;
        _medicineCatalog = medicineCatalog;
    }

    public override ReportType Type => ReportType.Supply;

    public override string Title => "Supply report";

    public override async Task<ReportResult> GenerateAsync(ReportFilter filter, CancellationToken cancellationToken = default)
    {
        var medicines = await _medicineCatalog.GetAllAsync(includeInactive: true, cancellationToken);
        var allowedMedicines = InCategory(medicines, filter.CategoryId).Select(m => m.Id).ToHashSet();

        var supplies = await _supplies.GetSuppliesAsync(filter.FromUtc, filter.ToUtcExclusive, filter.SupplierId, cancellationToken);

        // With a category filter, only the lines of that category are counted.
        var lines = supplies
            .Select(s => (Supply: s, Items: s.Items.Where(i => allowedMedicines.Contains(i.MedicineId)).ToList()))
            .Where(x => x.Items.Count > 0)
            .OrderByDescending(x => x.Supply.ReceivedDate ?? x.Supply.OrderDate)
            .ToList();

        var rows = lines.Select(x => new Dictionary<string, object?>
        {
            ["reference"] = x.Supply.ReferenceNumber,
            ["supplier"] = x.Supply.SupplierName,
            ["status"] = x.Supply.Status.ToString(),
            ["orderDate"] = DateOnly.FromDateTime(x.Supply.OrderDate),
            ["receivedDate"] = x.Supply.ReceivedDate is { } received ? (DateOnly?)DateOnly.FromDateTime(received) : null,
            ["items"] = x.Items.Count,
            ["quantity"] = x.Items.Sum(i => i.Quantity),
            ["cost"] = x.Items.Sum(i => i.Quantity * i.UnitCost)
        }).ToList();

        ReportColumn[] columns =
        [
            new("reference", "Reference"),
            new("supplier", "Supplier"),
            new("status", "Status"),
            new("orderDate", "Ordered", F.Date),
            new("receivedDate", "Received", F.Date),
            new("items", "Items", F.Number),
            new("quantity", "Units", F.Number),
            new("cost", "Cost", F.Currency)
        ];

        var received = lines.Where(x => x.Supply.Status == SupplyStatus.Received).ToList();
        ReportSummaryItem[] summary =
        [
            new("Supplies", Count(lines.Count)),
            new("Received", Count(received.Count)),
            new("Still on order", Count(lines.Count(x => x.Supply.Status == SupplyStatus.Ordered))),
            new("Units received", Count(received.Sum(x => x.Items.Sum(i => i.Quantity)))),
            new("Cost of received supplies", Money(received.Sum(x => x.Items.Sum(i => i.Quantity * i.UnitCost))))
        ];

        var supplierText = filter.SupplierId is null
            ? "All suppliers"
            : $"Supplier: {supplies.FirstOrDefault()?.SupplierName ?? $"#{filter.SupplierId}"}";

        return Result($"{DescribePeriod(filter)} · {supplierText} · {DescribeCategory(medicines, filter.CategoryId)}", columns, rows, summary);
    }
}
