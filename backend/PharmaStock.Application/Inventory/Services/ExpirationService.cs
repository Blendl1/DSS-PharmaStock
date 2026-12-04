using Microsoft.Extensions.Options;
using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Events;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Services;

public class ExpirationService : IExpirationService
{
    private readonly IBatchRepository _batches;
    private readonly IInventoryRepository _inventory;
    private readonly IMedicineCatalog _medicineCatalog;
    private readonly LowStockMonitor _lowStockMonitor;
    private readonly IInventoryEventPublisher _events;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;
    private readonly InventoryOptions _options;

    public ExpirationService(
        IBatchRepository batches,
        IInventoryRepository inventory,
        IMedicineCatalog medicineCatalog,
        LowStockMonitor lowStockMonitor,
        IInventoryEventPublisher events,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        TimeProvider time,
        IOptions<InventoryOptions> options)
    {
        _batches = batches;
        _inventory = inventory;
        _medicineCatalog = medicineCatalog;
        _lowStockMonitor = lowStockMonitor;
        _events = events;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _time = time;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<BatchDto>> GetExpiringAsync(int? daysAhead, CancellationToken cancellationToken = default)
    {
        var today = _time.Today();
        var days = Math.Clamp(daysAhead ?? _options.ExpirationWarningDays, 1, 365);
        var batches = await _batches.GetExpiringAsync(today, today.AddDays(days), cancellationToken);
        return await ToDtosAsync(batches, today, cancellationToken);
    }

    public async Task<IReadOnlyList<BatchDto>> GetExpiredAsync(CancellationToken cancellationToken = default)
    {
        var today = _time.Today();
        var batches = await _batches.GetPastExpirationAsync(today, cancellationToken);
        return await ToDtosAsync(batches, today, cancellationToken);
    }

    public async Task<ExpirationCheckResultDto> RunCheckAsync(CancellationToken cancellationToken = default)
    {
        var today = _time.Today();

        var pastExpiration = await _batches.GetPastExpirationAsync(today, cancellationToken);
        var newlyExpired = pastExpiration.Where(b => b.Status == BatchStatus.Active).ToList();
        foreach (var batch in newlyExpired)
            batch.Status = BatchStatus.Expired;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var expiring = await _batches.GetExpiringAsync(today, today.AddDays(_options.ExpirationWarningDays), cancellationToken);
        var names = await GetNamesAsync(newlyExpired.Concat(expiring), cancellationToken);

        foreach (var batch in newlyExpired)
        {
            await _events.PublishAsync(new BatchExpiredEvent(
                batch.Id, batch.MedicineId, names.NameOf(batch.MedicineId), batch.BatchNumber, batch.ExpirationDate, batch.QuantityOnHand), cancellationToken);
        }

        foreach (var batch in expiring)
        {
            await _events.PublishAsync(new BatchExpiringSoonEvent(
                batch.Id, batch.MedicineId, names.NameOf(batch.MedicineId), batch.BatchNumber, batch.ExpirationDate,
                batch.DaysUntilExpiration(today), batch.QuantityOnHand), cancellationToken);
        }

        var lowStockCount = await _lowStockMonitor.CheckAllAsync(cancellationToken);

        return new ExpirationCheckResultDto(newlyExpired.Count, expiring.Count, lowStockCount, _time.UtcNow());
    }

    public async Task<BatchDto> RemoveExpiredBatchAsync(int batchId, string? reason, CancellationToken cancellationToken = default)
    {
        var today = _time.Today();
        var batch = await _batches.GetByIdAsync(batchId, cancellationToken) ?? throw new NotFoundException("Batch", batchId);

        if (!batch.IsExpiredOn(today))
            throw new BusinessRuleException($"Batch {batch.BatchNumber} expires on {batch.ExpirationDate:yyyy-MM-dd}. Only expired batches can be removed; use a stock adjustment for other corrections.");
        if (batch.QuantityOnHand == 0)
            throw new BusinessRuleException($"Batch {batch.BatchNumber} has no units left to remove.");

        await WriteOffAsync(batch, reason, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var medicine = await _medicineCatalog.GetByIdAsync(batch.MedicineId, cancellationToken);
        return batch.ToDto(medicine?.DisplayName ?? $"Medicine #{batch.MedicineId}", today);
    }

    public async Task<int> RemoveAllExpiredAsync(CancellationToken cancellationToken = default)
    {
        var expired = await _batches.GetPastExpirationAsync(_time.Today(), cancellationToken);
        if (expired.Count == 0)
            return 0;

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            foreach (var batch in expired)
                await WriteOffAsync(batch, "Bulk removal of expired stock", cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }, cancellationToken);

        return expired.Count;
    }

    private async Task WriteOffAsync(Batch batch, string? reason, CancellationToken cancellationToken)
    {
        await _inventory.AddMovementAsync(new StockMovement
        {
            MedicineId = batch.MedicineId,
            BatchId = batch.Id,
            MovementType = MovementType.ExpiredRemoval,
            QuantityChange = -batch.QuantityOnHand,
            Reason = string.IsNullOrWhiteSpace(reason) ? "Expired stock removed" : reason.Trim(),
            PerformedBy = _currentUser.UserName,
            OccurredAt = _time.UtcNow()
        }, cancellationToken);

        batch.QuantityOnHand = 0;
        batch.Status = BatchStatus.Removed;
    }

    private async Task<IReadOnlyDictionary<int, MedicineSummaryDto>> GetNamesAsync(IEnumerable<Batch> batches, CancellationToken cancellationToken)
    {
        var medicines = await _medicineCatalog.GetByIdsAsync(batches.Select(b => b.MedicineId), cancellationToken);
        return medicines.ToDictionary(m => m.Id);
    }

    private async Task<IReadOnlyList<BatchDto>> ToDtosAsync(IReadOnlyList<Batch> batches, DateOnly today, CancellationToken cancellationToken)
    {
        var names = await GetNamesAsync(batches, cancellationToken);
        return batches.Select(b => b.ToDto(names.NameOf(b.MedicineId), today)).ToList();
    }
}
