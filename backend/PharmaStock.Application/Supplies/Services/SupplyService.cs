using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Supplies.Dtos;
using PharmaStock.Application.Supplies.Interfaces;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Application.Supplies.Services;

public class SupplyService : ISupplyService
{
    private readonly ISupplyRepository _supplies;
    private readonly ISupplierRepository _suppliers;
    private readonly IMedicineCatalog _medicineCatalog;
    private readonly IStockIntake _stockIntake;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;

    public SupplyService(
        ISupplyRepository supplies,
        ISupplierRepository suppliers,
        IMedicineCatalog medicineCatalog,
        IStockIntake stockIntake,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        TimeProvider time)
    {
        _supplies = supplies;
        _suppliers = suppliers;
        _medicineCatalog = medicineCatalog;
        _stockIntake = stockIntake;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _time = time;
    }

    public async Task<PagedResult<SupplyListItemDto>> SearchAsync(SupplyQuery query, CancellationToken cancellationToken = default)
    {
        var (items, total) = await _supplies.SearchAsync(query, cancellationToken);
        return new PagedResult<SupplyListItemDto>(items.Select(s => s.ToListItem()).ToList(), total, query.Page, query.PageSize);
    }

    public async Task<SupplyDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var supply = await GetExistingAsync(id, cancellationToken);
        return await ToDtoAsync(supply, cancellationToken);
    }

    public async Task<SupplyDto> CreateAsync(SaveSupplyRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureActiveSupplierAsync(request.SupplierId, cancellationToken);
        await ValidateItemsAsync(request.Items, cancellationToken);

        var supply = new Supply
        {
            ReferenceNumber = await GenerateReferenceNumberAsync(cancellationToken),
            SupplierId = request.SupplierId,
            OrderDate = request.OrderDate ?? _time.UtcNow(),
            ExpectedDeliveryDate = request.ExpectedDeliveryDate,
            Notes = request.Notes?.Trim(),
            CreatedBy = _currentUser.UserName,
            Items = request.Items.Select(ToSupplyItem).ToList()
        };

        await _supplies.AddAsync(supply, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(supply.Id, cancellationToken);
    }

    public async Task<SupplyDto> UpdateAsync(int id, SaveSupplyRequest request, CancellationToken cancellationToken = default)
    {
        var supply = await GetExistingAsync(id, cancellationToken);
        if (!supply.IsEditable)
            throw new BusinessRuleException($"Supply {supply.ReferenceNumber} is {supply.Status} and can no longer be edited.");

        if (request.SupplierId != supply.SupplierId)
            await EnsureActiveSupplierAsync(request.SupplierId, cancellationToken);
        await ValidateItemsAsync(request.Items, cancellationToken);

        supply.SupplierId = request.SupplierId;
        supply.OrderDate = request.OrderDate ?? supply.OrderDate;
        supply.ExpectedDeliveryDate = request.ExpectedDeliveryDate;
        supply.Notes = request.Notes?.Trim();

        _supplies.RemoveItems(supply.Items.ToList());
        supply.Items.Clear();
        foreach (var item in request.Items)
            supply.Items.Add(ToSupplyItem(item));

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<SupplyDto> CancelAsync(int id, CancellationToken cancellationToken = default)
    {
        var supply = await GetExistingAsync(id, cancellationToken);
        if (supply.Status != SupplyStatus.Ordered)
            throw new BusinessRuleException($"Only ordered supplies can be cancelled. {supply.ReferenceNumber} is {supply.Status}.");

        supply.Status = SupplyStatus.Cancelled;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(supply, cancellationToken);
    }

    public async Task<SupplyDto> ReceiveAsync(int id, ReceiveSupplyRequest request, CancellationToken cancellationToken = default)
    {
        var supply = await GetExistingAsync(id, cancellationToken);
        if (supply.Status != SupplyStatus.Ordered)
            throw new BusinessRuleException($"Supply {supply.ReferenceNumber} is {supply.Status} and cannot be received.");

        ValidateReceipt(supply, request);

        var lines = request.Items.ToDictionary(i => i.SupplyItemId);

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            foreach (var item in supply.Items)
            {
                var line = lines[item.Id];
                item.ReceivedQuantity = line.ReceivedQuantity;
                item.BatchNumber = line.ReceivedQuantity > 0 ? line.BatchNumber!.Trim() : null;
                item.ExpirationDate = line.ReceivedQuantity > 0 ? line.ExpirationDate : null;
            }

            supply.Status = SupplyStatus.Received;
            supply.ReceivedDate = request.ReceivedDate ?? _time.UtcNow();
            supply.ReceivedBy = _currentUser.UserName;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var intake = new StockIntakeRequest(
                supply.Id,
                supply.ReferenceNumber,
                supply.Items
                    .Where(i => i.ReceivedQuantity > 0)
                    .Select(i => new StockIntakeItem(i.Id, i.MedicineId, i.BatchNumber!, i.ExpirationDate!.Value, i.ReceivedQuantity!.Value, i.UnitCost))
                    .ToList());

            await _stockIntake.RegisterSupplyAsync(intake, cancellationToken);
        }, cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    private void ValidateReceipt(Supply supply, ReceiveSupplyRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        var today = _time.Today();

        var duplicateLines = request.Items.GroupBy(i => i.SupplyItemId).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (duplicateLines.Count > 0)
            errors["Items"] = [$"Supply item(s) {string.Join(", ", duplicateLines)} appear more than once."];

        var itemIds = supply.Items.Select(i => i.Id).ToHashSet();
        var missing = itemIds.Except(request.Items.Select(i => i.SupplyItemId)).ToList();
        if (missing.Count > 0)
            errors["Items"] = ["Every item of the supply must be listed. Use quantity 0 for items that were not delivered."];

        var seenBatches = new HashSet<(int MedicineId, string BatchNumber)>();

        for (var index = 0; index < request.Items.Count; index++)
        {
            var line = request.Items[index];
            var item = supply.Items.FirstOrDefault(i => i.Id == line.SupplyItemId);
            var prefix = $"Items[{index}]";

            if (item is null)
            {
                errors[$"{prefix}.SupplyItemId"] = [$"Item {line.SupplyItemId} does not belong to this supply."];
                continue;
            }

            if (line.ReceivedQuantity == 0)
                continue;

            if (line.ReceivedQuantity > item.OrderedQuantity)
                errors[$"{prefix}.ReceivedQuantity"] = [$"Received quantity cannot exceed the ordered quantity ({item.OrderedQuantity})."];

            if (string.IsNullOrWhiteSpace(line.BatchNumber))
                errors[$"{prefix}.BatchNumber"] = ["Batch number is required for delivered items."];
            else if (!seenBatches.Add((item.MedicineId, line.BatchNumber.Trim().ToUpperInvariant())))
                errors[$"{prefix}.BatchNumber"] = ["The same batch number is listed twice for this medicine."];

            if (line.ExpirationDate is null)
                errors[$"{prefix}.ExpirationDate"] = ["Expiration date is required for delivered items."];
            else if (line.ExpirationDate <= today)
                errors[$"{prefix}.ExpirationDate"] = ["Expired or same-day-expiring stock cannot be received."];
        }

        if (errors.Count > 0)
            throw new ValidationException(errors);

        if (request.Items.All(i => i.ReceivedQuantity == 0))
            throw new BusinessRuleException("No quantity was received. Cancel the supply instead.");
    }

    private async Task EnsureActiveSupplierAsync(int supplierId, CancellationToken cancellationToken)
    {
        var supplier = await _suppliers.GetByIdAsync(supplierId, cancellationToken);
        if (supplier is null)
            throw new ValidationException(nameof(SaveSupplyRequest.SupplierId), "The selected supplier does not exist.");
        if (!supplier.IsActive)
            throw new ValidationException(nameof(SaveSupplyRequest.SupplierId), $"Supplier '{supplier.Name}' is inactive.");
    }

    private async Task ValidateItemsAsync(IReadOnlyList<SupplyItemRequest> items, CancellationToken cancellationToken)
    {
        if (items.Count == 0)
            throw new ValidationException(nameof(SaveSupplyRequest.Items), "A supply needs at least one item.");

        if (items.GroupBy(i => i.MedicineId).Any(g => g.Count() > 1))
            throw new ValidationException(nameof(SaveSupplyRequest.Items), "Each medicine can appear only once in a supply.");

        var medicines = await _medicineCatalog.GetByIdsAsync(items.Select(i => i.MedicineId), cancellationToken);
        var known = medicines.ToDictionary(m => m.Id);

        foreach (var item in items)
        {
            if (!known.TryGetValue(item.MedicineId, out var medicine))
                throw new ValidationException(nameof(SaveSupplyRequest.Items), $"Medicine {item.MedicineId} does not exist.");
            if (!medicine.IsActive)
                throw new ValidationException(nameof(SaveSupplyRequest.Items), $"Medicine '{medicine.DisplayName}' is inactive and cannot be ordered.");
        }
    }

    private async Task<string> GenerateReferenceNumberAsync(CancellationToken cancellationToken)
    {
        var prefix = $"SUP-{_time.Today():yyyyMMdd}-";
        var count = await _supplies.CountByReferencePrefixAsync(prefix, cancellationToken);
        return $"{prefix}{count + 1:000}";
    }

    private async Task<Supply> GetExistingAsync(int id, CancellationToken cancellationToken) =>
        await _supplies.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Supply", id);

    private async Task<SupplyDto> ToDtoAsync(Supply supply, CancellationToken cancellationToken)
    {
        var medicines = await _medicineCatalog.GetByIdsAsync(supply.Items.Select(i => i.MedicineId), cancellationToken);
        return supply.ToDto(medicines.ToDictionary(m => m.Id));
    }

    private static SupplyItem ToSupplyItem(SupplyItemRequest item) => new()
    {
        MedicineId = item.MedicineId,
        OrderedQuantity = item.Quantity,
        UnitCost = item.UnitCost
    };
}
