using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Events;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Tests.Inventory;

public class InventoryServiceTests
{
    private readonly InventoryTestContext _ctx = new(defaultMinimum: 10);

    [Fact]
    public async Task Dispense_TakesTheBatchThatExpiresFirst()
    {
        _ctx.AddBatch(1, "LATE", 20, expiresInDays: 300);
        _ctx.AddBatch(1, "EARLY", 5, expiresInDays: 40);

        var result = await _ctx.Inventory.DispenseAsync(new DispenseRequest { MedicineId = 1, Quantity = 8 });

        Assert.Collection(result.Allocations,
            a => { Assert.Equal("EARLY", a.BatchNumber); Assert.Equal(5, a.Quantity); },
            a => { Assert.Equal("LATE", a.BatchNumber); Assert.Equal(3, a.Quantity); });
        Assert.Equal(17, result.RemainingAvailable);

        var early = await _ctx.Db.Set<Batch>().SingleAsync(b => b.BatchNumber == "EARLY");
        Assert.Equal(BatchStatus.Depleted, early.Status);
        Assert.Equal(2, await _ctx.Db.Set<StockMovement>().CountAsync(m => m.MovementType == MovementType.Dispense));
    }

    [Fact]
    public async Task Dispense_NeverUsesExpiredBatches()
    {
        _ctx.AddBatch(1, "EXPIRED", 50, expiresInDays: -1);
        _ctx.AddBatch(1, "GOOD", 5, expiresInDays: 100);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _ctx.Inventory.DispenseAsync(new DispenseRequest { MedicineId = 1, Quantity = 6 }));
    }

    [Fact]
    public async Task Dispense_BelowMinimum_PublishesLowStockEvent()
    {
        _ctx.AddBatch(1, "B1", 12, expiresInDays: 100);

        await _ctx.Inventory.DispenseAsync(new DispenseRequest { MedicineId = 1, Quantity = 5 });

        var lowStock = Assert.IsType<LowStockDetectedEvent>(Assert.Single(_ctx.Observer.Events));
        Assert.Equal(7, lowStock.AvailableQuantity);
        Assert.Equal(10, lowStock.MinimumStockLevel);
    }

    [Fact]
    public async Task Overview_CountsOnlyUnexpiredStockAsAvailable()
    {
        _ctx.AddBatch(1, "OK", 30, expiresInDays: 60);
        _ctx.AddBatch(1, "OLD", 15, expiresInDays: -3);

        var paracetamol = (await _ctx.Inventory.GetOverviewAsync(new InventoryQuery())).Single(o => o.MedicineId == 1);

        Assert.Equal(30, paracetamol.AvailableQuantity);
        Assert.Equal(15, paracetamol.ExpiredQuantity);
        Assert.False(paracetamol.IsLowStock);
    }

    [Fact]
    public async Task Overview_LowStockOnly_IncludesMedicinesWithoutStock()
    {
        _ctx.AddBatch(1, "OK", 30, expiresInDays: 60);

        var low = await _ctx.Inventory.GetOverviewAsync(new InventoryQuery { LowStockOnly = true });

        var item = Assert.Single(low);
        Assert.Equal(2, item.MedicineId);
        Assert.Equal(0, item.AvailableQuantity);
    }

    [Fact]
    public async Task StockIntake_CreatesBatchAndReceiptMovement_AndMergesRepeatedBatch()
    {
        var expires = Support.FixedTimeProvider.Today.AddYears(1);
        await _ctx.Intake.RegisterSupplyAsync(new StockIntakeRequest(1, "SUP-1", [new StockIntakeItem(10, 1, "PCM-9", expires, 40, 1.1m)]));
        await _ctx.Intake.RegisterSupplyAsync(new StockIntakeRequest(2, "SUP-2", [new StockIntakeItem(11, 1, "PCM-9", expires, 10, 1.1m)]));

        var batch = await _ctx.Db.Set<Batch>().SingleAsync();
        Assert.Equal(50, batch.QuantityOnHand);
        Assert.Equal(50, batch.QuantityReceived);
        Assert.Equal(10, batch.SupplyItemId);
        Assert.Equal(2, await _ctx.Db.Set<StockMovement>().CountAsync(m => m.MovementType == MovementType.Receipt));
        Assert.True(await _ctx.Db.Set<InventoryItem>().AnyAsync(i => i.MedicineId == 1));
    }

    [Fact]
    public async Task AdjustBatch_RecordsDifferenceAsMovement()
    {
        var batch = _ctx.AddBatch(1, "B1", 30, expiresInDays: 60);

        var adjusted = await _ctx.Inventory.AdjustBatchAsync(batch.Id, new AdjustBatchRequest { NewQuantity = 26, Reason = "Count correction" });

        Assert.Equal(26, adjusted.QuantityOnHand);
        var movement = await _ctx.Db.Set<StockMovement>().SingleAsync();
        Assert.Equal(-4, movement.QuantityChange);
        Assert.Equal(MovementType.Adjustment, movement.MovementType);
    }
}
