using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Contracts.Supplies;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Application.Reports.Generators;
using PharmaStock.Domain.Reports;

namespace PharmaStock.Application.Reports;

/// <summary>
/// Factory pattern: creates the generator for a requested report type. Callers only know
/// <see cref="IReportGenerator"/>, so adding a report type means adding a generator and one
/// line here.
/// </summary>
public class ReportFactory
{
    private static readonly IReadOnlyList<ReportTypeInfoDto> Catalog =
    [
        new(ReportType.Inventory, "General inventory", "Available stock, minimum levels and stock value per medicine.",
            UsesDateRange: false, UsesCategory: true, UsesSupplier: false, UsesDaysAhead: false),
        new(ReportType.LowStock, "Low stock", "Medicines below their minimum stock level and how many units are missing.",
            UsesDateRange: false, UsesCategory: true, UsesSupplier: false, UsesDaysAhead: false),
        new(ReportType.ExpirationWarning, "Expiration warnings", "Batches that expire within the chosen number of days.",
            UsesDateRange: false, UsesCategory: true, UsesSupplier: false, UsesDaysAhead: true),
        new(ReportType.Expired, "Expired medicines", "Expired batches still on the shelf and units written off in a period.",
            UsesDateRange: true, UsesCategory: true, UsesSupplier: false, UsesDaysAhead: false),
        new(ReportType.Supply, "Supplies", "Supply orders and deliveries with quantities and cost.",
            UsesDateRange: true, UsesCategory: true, UsesSupplier: true, UsesDaysAhead: false)
    ];

    private readonly IMedicineCatalog _medicineCatalog;
    private readonly IInventoryReader _inventoryReader;
    private readonly ISupplyReader _supplyReader;
    private readonly TimeProvider _time;

    public ReportFactory(IMedicineCatalog medicineCatalog, IInventoryReader inventoryReader, ISupplyReader supplyReader, TimeProvider time)
    {
        _medicineCatalog = medicineCatalog;
        _inventoryReader = inventoryReader;
        _supplyReader = supplyReader;
        _time = time;
    }

    public IReadOnlyList<ReportTypeInfoDto> AvailableReports => Catalog;

    public IReportGenerator Create(ReportType type) => type switch
    {
        ReportType.Inventory => new InventoryReportGenerator(_medicineCatalog, _inventoryReader, _time),
        ReportType.LowStock => new LowStockReportGenerator(_medicineCatalog, _inventoryReader, _time),
        ReportType.ExpirationWarning => new ExpirationWarningReportGenerator(_medicineCatalog, _inventoryReader, _time),
        ReportType.Expired => new ExpiredReportGenerator(_medicineCatalog, _inventoryReader, _time),
        ReportType.Supply => new SupplyReportGenerator(_supplyReader, _medicineCatalog, _time),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown report type.")
    };
}
