using Microsoft.Extensions.Options;
using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Services;

public class InventoryService : IInventoryService
{
    private readonly IBatchRepository _batches;
    private readonly IInventoryRepository _inventory;
    private readonly IMedicineCatalog _medicineCatalog;
    private readonly LowStockMonitor _lowStockMonitor;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;
    private readonly InventoryOptions _options;

    public InventoryService(
        IBatchRepository batches,
        IInventoryRepository inventory,
        IMedicineCatalog medicineCatalog,
        LowStockMonitor lowStockMonitor,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        TimeProvider time,
        IOptions<InventoryOptions> options)
    {
        _batches = batches;
        _inventory = inventory;
        _medicineCatalog = medicineCatalog;
        _lowStockMonitor = lowStockMonitor;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _time = time;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<StockOverviewItemDto>> GetOverviewAsync(InventoryQuery query, CancellationToken cancellationToken = default)
    {
        var today = _time.Today();
        IEnumerable<MedicineSummaryDto> medicines = await _medicineCatalog.GetAllAsync(includeInactive: false, cancellationToken);

        if (query.CategoryId is not null)
            medicines = medicines.Where(m => m.CategoryId == query.CategoryId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            medicines = medicines.Where(m =>
                m.DisplayName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || (m.Barcode?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var items = (await _inventory.GetItemsAsync(cancellationToken)).ToDictionary(i => i.MedicineId);
        var totals = StockCalculator.Summarize(await _batches.GetWithStockAsync(null, cancellationToken), today);

        var overview = medicines.Select(m =>
        {
            var t = totals.GetValueOrDefault(m.Id) ?? MedicineStockTotals.Empty(m.Id);
            items.TryGetValue(m.Id, out var item);
            var minimum = item?.MinimumStockLevel ?? _options.DefaultMinimumStockLevel;

            return new StockOverviewItemDto(
                m.Id,
                m.DisplayName,
                m.CategoryId,
                m.CategoryName,
                t.AvailableQuantity,
                minimum,
                t.AvailableQuantity < minimum,
                t.ActiveBatchCount,
                t.ExpiredQuantity,
                t.NearestExpiration,
                item?.StorageLocation);
        });

        if (query.LowStockOnly)
            overview = overview.Where(o => o.IsLowStock);

        return overview.OrderBy(o => o.MedicineName).ToList();
    }

    public async Task<MedicineStockDto> GetMedicineStockAsync(int medicineId, CancellationToken cancellationToken = default)
    {
        var medicine = await GetMedicineAsync(medicineId, cancellationToken);
        var today = _time.Today();

        var item = await _inventory.GetItemAsync(medicineId, cancellationToken);
        var batches = await _batches.GetByMedicineAsync(medicineId, cancellationToken);
        var totals = StockCalculator.Summarize(medicineId, batches, today);
        var minimum = item?.MinimumStockLevel ?? _options.DefaultMinimumStockLevel;

        return new MedicineStockDto(
            medicineId,
            medicine.DisplayName,
            medicine.CategoryName,
            medicine.IsActive,
            totals.AvailableQuantity,
            minimum,
            totals.AvailableQuantity < minimum,
            totals.ExpiredQuantity,
            item?.StorageLocation,
            batches.Select(b => b.ToDto(medicine.DisplayName, today)).ToList());
    }

    public async Task<MedicineStockDto> SetMinimumStockAsync(int medicineId, SetMinimumStockRequest request, CancellationToken cancellationToken = default)
    {
        await GetMedicineAsync(medicineId, cancellationToken);

        var item = await GetOrCreateItemAsync(medicineId, cancellationToken);
        item.MinimumStockLevel = request.MinimumStockLevel;
        item.StorageLocation = string.IsNullOrWhiteSpace(request.StorageLocation) ? null : request.StorageLocation.Trim();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _lowStockMonitor.CheckMedicineAsync(medicineId, cancellationToken);
        return await GetMedicineStockAsync(medicineId, cancellationToken);
    }

    public async Task<IReadOnlyList<BatchDto>> GetBatchesAsync(BatchQuery query, CancellationToken cancellationToken = default)
    {
        var batches = await _batches.SearchAsync(query, cancellationToken);
        var names = await GetMedicineNamesAsync(batches.Select(b => b.MedicineId), cancellationToken);
        var today = _time.Today();
        return batches.Select(b => b.ToDto(names.NameOf(b.MedicineId), today)).ToList();
    }

    public async Task<BatchDto> GetBatchAsync(int batchId, CancellationToken cancellationToken = default)
    {
        var batch = await GetExistingBatchAsync(batchId, cancellationToken);
        var medicine = await _medicineCatalog.GetByIdAsync(batch.MedicineId, cancellationToken);
        return batch.ToDto(medicine?.DisplayName ?? $"Medicine #{batch.MedicineId}", _time.Today());
    }

    public async Task<BatchDto> AddBatchAsync(CreateBatchRequest request, CancellationToken cancellationToken = default)
    {
        var medicine = await GetMedicineAsync(request.MedicineId, cancellationToken);
        if (!medicine.IsActive)
            throw new ValidationException(nameof(request.MedicineId), $"Medicine '{medicine.DisplayName}' is inactive.");

        var today = _time.Today();
        if (request.ExpirationDate <= today)
            throw new ValidationException(nameof(request.ExpirationDate), "The expiration date must be in the future.");

        var batchNumber = request.BatchNumber.Trim();
        if (await _batches.FindAsync(request.MedicineId, batchNumber, cancellationToken) is not null)
            throw new ValidationException(nameof(request.BatchNumber), $"Batch {batchNumber} already exists for this medicine. Adjust its quantity instead.");

        var now = _time.UtcNow();
        var batch = new Batch
        {
            MedicineId = request.MedicineId,
            BatchNumber = batchNumber,
            ExpirationDate = request.ExpirationDate,
            QuantityReceived = request.Quantity,
            QuantityOnHand = request.Quantity,
            UnitCost = request.UnitCost,
            ReceivedDate = now
        };

        await _batches.AddAsync(batch, cancellationToken);
        await GetOrCreateItemAsync(request.MedicineId, cancellationToken);
        await _inventory.AddMovementAsync(new StockMovement
        {
            MedicineId = request.MedicineId,
            Batch = batch,
            MovementType = MovementType.Receipt,
            QuantityChange = request.Quantity,
            Reason = string.IsNullOrWhiteSpace(request.Reason) ? "Manual batch registration" : request.Reason.Trim(),
            PerformedBy = _currentUser.UserName,
            OccurredAt = now
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return batch.ToDto(medicine.DisplayName, today);
    }

    public async Task<BatchDto> AdjustBatchAsync(int batchId, AdjustBatchRequest request, CancellationToken cancellationToken = default)
    {
        var batch = await GetExistingBatchAsync(batchId, cancellationToken);
        if (batch.Status == BatchStatus.Removed)
            throw new BusinessRuleException($"Batch {batch.BatchNumber} was removed from inventory and cannot be adjusted.");

        var difference = request.NewQuantity - batch.QuantityOnHand;
        if (difference != 0)
        {
            batch.QuantityOnHand = request.NewQuantity;
            if (batch.QuantityOnHand == 0 && batch.Status == BatchStatus.Active)
                batch.Status = BatchStatus.Depleted;
            else if (batch.QuantityOnHand > 0 && batch.Status == BatchStatus.Depleted)
                batch.Status = BatchStatus.Active;

            await _inventory.AddMovementAsync(new StockMovement
            {
                MedicineId = batch.MedicineId,
                BatchId = batch.Id,
                MovementType = MovementType.Adjustment,
                QuantityChange = difference,
                Reason = request.Reason.Trim(),
                PerformedBy = _currentUser.UserName,
                OccurredAt = _time.UtcNow()
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (difference < 0)
                await _lowStockMonitor.CheckMedicineAsync(batch.MedicineId, cancellationToken);
        }

        return await GetBatchAsync(batchId, cancellationToken);
    }

    public async Task<DispenseResultDto> DispenseAsync(DispenseRequest request, CancellationToken cancellationToken = default)
    {
        var medicine = await GetMedicineAsync(request.MedicineId, cancellationToken);
        var today = _time.Today();

        var batches = StockCalculator
            .InDispensingOrder(await _batches.GetWithStockAsync(request.MedicineId, cancellationToken), today)
            .ToList();

        var available = batches.Sum(b => b.QuantityOnHand);
        if (available < request.Quantity)
            throw new BusinessRuleException($"Only {available} units of {medicine.DisplayName} are available; {request.Quantity} were requested.");

        var now = _time.UtcNow();
        var remaining = request.Quantity;
        var allocations = new List<BatchAllocationDto>();

        foreach (var batch in batches)
        {
            if (remaining == 0)
                break;

            var take = Math.Min(remaining, batch.QuantityOnHand);
            batch.Withdraw(take);
            remaining -= take;
            allocations.Add(new BatchAllocationDto(batch.Id, batch.BatchNumber, batch.ExpirationDate, take));

            await _inventory.AddMovementAsync(new StockMovement
            {
                MedicineId = batch.MedicineId,
                BatchId = batch.Id,
                MovementType = MovementType.Dispense,
                QuantityChange = -take,
                Reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim(),
                PerformedBy = _currentUser.UserName,
                OccurredAt = now
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _lowStockMonitor.CheckMedicineAsync(request.MedicineId, cancellationToken);

        return new DispenseResultDto(medicine.Id, medicine.DisplayName, request.Quantity, available - request.Quantity, allocations);
    }

    public async Task<PagedResult<StockMovementDto>> GetMovementsAsync(MovementQuery query, CancellationToken cancellationToken = default)
    {
        var (items, total) = await _inventory.SearchMovementsAsync(query, cancellationToken);
        var names = await GetMedicineNamesAsync(items.Select(m => m.MedicineId), cancellationToken);

        var dtos = items.Select(m => new StockMovementDto(
            m.Id,
            m.MedicineId,
            names.NameOf(m.MedicineId),
            m.BatchId,
            m.Batch?.BatchNumber ?? string.Empty,
            m.MovementType,
            m.QuantityChange,
            m.Reason,
            m.PerformedBy,
            m.OccurredAt)).ToList();

        return new PagedResult<StockMovementDto>(dtos, total, query.Page, query.PageSize);
    }

    private async Task<MedicineSummaryDto> GetMedicineAsync(int medicineId, CancellationToken cancellationToken) =>
        await _medicineCatalog.GetByIdAsync(medicineId, cancellationToken) ?? throw new NotFoundException("Medicine", medicineId);

    private async Task<Batch> GetExistingBatchAsync(int batchId, CancellationToken cancellationToken) =>
        await _batches.GetByIdAsync(batchId, cancellationToken) ?? throw new NotFoundException("Batch", batchId);

    private async Task<IReadOnlyDictionary<int, MedicineSummaryDto>> GetMedicineNamesAsync(IEnumerable<int> medicineIds, CancellationToken cancellationToken)
    {
        var medicines = await _medicineCatalog.GetByIdsAsync(medicineIds, cancellationToken);
        return medicines.ToDictionary(m => m.Id);
    }

    private async Task<InventoryItem> GetOrCreateItemAsync(int medicineId, CancellationToken cancellationToken)
    {
        var item = await _inventory.GetItemAsync(medicineId, cancellationToken);
        if (item is not null)
            return item;

        item = new InventoryItem { MedicineId = medicineId, MinimumStockLevel = _options.DefaultMinimumStockLevel };
        await _inventory.AddItemAsync(item, cancellationToken);
        return item;
    }
}
