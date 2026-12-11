using System.Text;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Supplies;
using PharmaStock.Application.Reports;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Application.Reports.Generators;
using PharmaStock.Application.Reports.Services;
using PharmaStock.Domain.Reports;
using PharmaStock.Domain.Supplies;
using PharmaStock.Tests.Fakes;
using PharmaStock.Tests.Support;

namespace PharmaStock.Tests.Reports;

public class ReportTests
{
    private readonly FakeMedicineCatalog _catalog = new FakeMedicineCatalog()
        .Add(1, "Paracetamol", categoryId: 1, categoryName: "Analgesics")
        .Add(2, "Amoxicillin", categoryId: 2, categoryName: "Antibiotics")
        .Add(3, "Ibuprofen", categoryId: 1, categoryName: "Analgesics");

    private readonly FakeInventoryReader _inventory = new();
    private readonly FakeSupplyReader _supplies = new();
    private readonly ReportFactory _factory;

    public ReportTests()
    {
        _factory = new ReportFactory(_catalog, _inventory, _supplies, new FixedTimeProvider());
    }

    [Theory]
    [InlineData(ReportType.Inventory, typeof(InventoryReportGenerator))]
    [InlineData(ReportType.LowStock, typeof(LowStockReportGenerator))]
    [InlineData(ReportType.ExpirationWarning, typeof(ExpirationWarningReportGenerator))]
    [InlineData(ReportType.Expired, typeof(ExpiredReportGenerator))]
    [InlineData(ReportType.Supply, typeof(SupplyReportGenerator))]
    public void Factory_CreatesMatchingGenerator(ReportType type, Type expected)
    {
        var generator = _factory.Create(type);

        Assert.IsType(expected, generator);
        Assert.Equal(type, generator.Type);
    }

    [Fact]
    public void Factory_DescribesEveryReportType()
    {
        Assert.Equal(Enum.GetValues<ReportType>().Length, _factory.AvailableReports.Count);
    }

    [Fact]
    public async Task ReportService_RejectsReversedDateRange()
    {
        var service = new ReportService(_factory, null!, null!, new FakeCurrentUser(), new FixedTimeProvider());
        var filter = new ReportFilter { From = new DateOnly(2026, 6, 10), To = new DateOnly(2026, 6, 1) };

        var error = await Assert.ThrowsAsync<PharmaStock.Application.Common.Exceptions.ValidationException>(
            () => service.GenerateAsync(ReportType.Supply, filter));

        Assert.Contains(nameof(ReportFilter.From), error.Errors.Keys);
    }

    [Fact]
    public async Task LowStockReport_ListsOnlyLowStockMedicinesOfSelectedCategory()
    {
        _inventory.StockLevels.AddRange(
        [
            new StockLevelDto(1, 2, 2m, 10, true, 0, null),
            new StockLevelDto(2, 0, 0m, 5, true, 0, null),
            new StockLevelDto(3, 50, 50m, 10, false, 0, null)
        ]);

        var report = await _factory.Create(ReportType.LowStock).GenerateAsync(new ReportFilter { CategoryId = 1 });

        var row = Assert.Single(report.Rows);
        Assert.Equal("Paracetamol 10 mg", row["medicine"]);
        Assert.Equal(8, row["shortage"]);
    }

    [Fact]
    public async Task SupplyReport_CountsOnlyReceivedSuppliesInCost()
    {
        var day = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc);
        _supplies.Supplies.AddRange(
        [
            new SupplyInfoDto(1, "SUP-1", 1, "MedSupply", SupplyStatus.Received, day, day, [new SupplyItemInfoDto(1, 10, 2m)]),
            new SupplyInfoDto(2, "SUP-2", 1, "MedSupply", SupplyStatus.Ordered, day, null, [new SupplyItemInfoDto(2, 5, 4m)])
        ]);

        var report = await _factory.Create(ReportType.Supply).GenerateAsync(new ReportFilter
        {
            From = new DateOnly(2026, 5, 1),
            To = new DateOnly(2026, 5, 31)
        });

        Assert.Equal(2, report.Rows.Count);
        Assert.Contains(report.Summary, s => s.Label == "Cost of received supplies" && s.Value == "20.00");
    }

    [Fact]
    public void CsvWriter_QuotesValuesWithCommas()
    {
        var report = new ReportResult(
            ReportType.Inventory, "Test", "", DateTime.UtcNow,
            [new ReportColumn("name", "Name"), new ReportColumn("qty", "Qty", ReportColumnFormat.Number)],
            [new Dictionary<string, object?> { ["name"] = "Vitamin C, chewable", ["qty"] = 4 }],
            []);

        var csv = Encoding.UTF8.GetString(CsvReportWriter.Write(report)).TrimStart('﻿');

        Assert.Contains("\"Vitamin C, chewable\",4", csv);
    }
}
