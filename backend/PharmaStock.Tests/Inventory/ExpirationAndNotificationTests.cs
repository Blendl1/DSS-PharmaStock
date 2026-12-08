using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Inventory.Events;
using PharmaStock.Application.Inventory.Notifications;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Tests.Inventory;

public class ExpirationAndNotificationTests
{
    private readonly InventoryTestContext _ctx = new(defaultMinimum: 0);

    [Fact]
    public async Task RunCheck_MarksPastDateBatchesExpired_AndRaisesEvents()
    {
        var expired = _ctx.AddBatch(1, "OLD", 10, expiresInDays: -2);
        _ctx.AddBatch(1, "SOON", 10, expiresInDays: 5);
        _ctx.AddBatch(2, "FINE", 10, expiresInDays: 200);

        var result = await _ctx.Expiration.RunCheckAsync();

        Assert.Equal(1, result.NewlyExpiredBatches);
        Assert.Equal(1, result.ExpiringSoonBatches);
        Assert.Equal(BatchStatus.Expired, (await _ctx.Db.Set<Batch>().SingleAsync(b => b.Id == expired.Id)).Status);
        Assert.Contains(_ctx.Observer.Events, e => e is BatchExpiredEvent { BatchNumber: "OLD" });
        Assert.Contains(_ctx.Observer.Events, e => e is BatchExpiringSoonEvent { BatchNumber: "SOON", DaysLeft: 5 });
    }

    [Fact]
    public async Task RemoveExpiredBatch_WritesOffRemainingUnits()
    {
        var batch = _ctx.AddBatch(1, "OLD", 12, expiresInDays: -1);

        var removed = await _ctx.Expiration.RemoveExpiredBatchAsync(batch.Id, null);

        Assert.Equal(BatchStatus.Removed, removed.Status);
        Assert.Equal(0, removed.QuantityOnHand);
        var movement = await _ctx.Db.Set<StockMovement>().SingleAsync();
        Assert.Equal(MovementType.ExpiredRemoval, movement.MovementType);
        Assert.Equal(-12, movement.QuantityChange);
    }

    [Fact]
    public async Task RemoveExpiredBatch_RejectsBatchThatHasNotExpired()
    {
        var batch = _ctx.AddBatch(1, "GOOD", 12, expiresInDays: 10);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _ctx.Expiration.RemoveExpiredBatchAsync(batch.Id, null));
    }

    [Fact]
    public async Task NotificationObserver_CreatesOneUnreadNotificationPerProblem()
    {
        var lowStock = new LowStockDetectedEvent(1, "Paracetamol 10 mg", 3, 10);

        await _ctx.NotificationObserver.OnEventAsync(lowStock);
        await _ctx.NotificationObserver.OnEventAsync(lowStock);

        var notification = await _ctx.Db.Set<Notification>().SingleAsync();
        Assert.Equal(NotificationType.LowStock, notification.Type);
        Assert.Equal(1, notification.MedicineId);
    }

    [Fact]
    public async Task Publisher_KeepsNotifyingWhenOneObserverFails()
    {
        _ctx.Publisher.Subscribe(new ThrowingObserver());
        var second = new Fakes.RecordingObserver();
        _ctx.Publisher.Subscribe(second);

        await _ctx.Publisher.PublishAsync(new LowStockDetectedEvent(1, "Paracetamol", 0, 5));

        Assert.Single(second.Events);
    }

    [Theory]
    [InlineData(0, NotificationSeverity.Critical)]
    [InlineData(4, NotificationSeverity.Warning)]
    public void Factory_SetsLowStockSeverityFromQuantity(int available, NotificationSeverity expected)
    {
        var notification = new NotificationFactory().Create(new LowStockDetectedEvent(1, "Paracetamol", available, 10), DateTime.UtcNow);

        Assert.Equal(expected, notification.Severity);
    }

    [Fact]
    public void Factory_CreatesExpiredNotificationLinkedToBatch()
    {
        var notification = new NotificationFactory().Create(
            new BatchExpiredEvent(7, 1, "Paracetamol", "B7", new DateOnly(2026, 6, 1), 20), DateTime.UtcNow);

        Assert.Equal(NotificationType.Expired, notification.Type);
        Assert.Equal(NotificationSeverity.Critical, notification.Severity);
        Assert.Equal(7, notification.BatchId);
    }

    private sealed class ThrowingObserver : IInventoryObserver
    {
        public Task OnEventAsync(InventoryEvent inventoryEvent, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Observer failure");
    }
}
