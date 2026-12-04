using Microsoft.Extensions.Options;
using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Contracts.Inventory;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Services;

/// <summary>
/// Implements <see cref="IStockIntake"/>: turns the lines of a received supply into batches
/// and receipt movements.
/// </summary>
public class StockIntakeService : IStockIntake
{
    private readonly IBatchRepository _batches;
    private readonly IInventoryRepository _inventory;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;
    private readonly InventoryOptions _options;

    public StockIntakeService(
        IBatchRepository batches,
        IInventoryRepository inventory,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        TimeProvider time,
        IOptions<InventoryOptions> options)
    {
        _batches = batches;
        _inventory = inventory;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _time = time;
        _options = options.Value;
    }

    public async Task RegisterSupplyAsync(StockIntakeRequest request, CancellationToken cancellationToken = default)
    {
        var now = _time.UtcNow();
        var medicinesWithItem = new HashSet<int>();

        foreach (var line in request.Items.Where(i => i.Quantity > 0))
        {
            var batchNumber = line.BatchNumber.Trim();
            var batch = await _batches.FindAsync(line.MedicineId, batchNumber, cancellationToken);

            if (batch is null)
            {
                batch = new Batch
                {
                    MedicineId = line.MedicineId,
                    BatchNumber = batchNumber,
                    ExpirationDate = line.ExpirationDate,
                    QuantityReceived = line.Quantity,
                    QuantityOnHand = line.Quantity,
                    UnitCost = line.UnitCost,
                    ReceivedDate = now,
                    SupplyItemId = line.SupplyItemId
                };
                await _batches.AddAsync(batch, cancellationToken);
            }
            else
            {
                // The same batch delivered again (split delivery) is added to the existing record.
                if (batch.ExpirationDate != line.ExpirationDate)
                    throw new BusinessRuleException(
                        $"Batch {batchNumber} is already registered with expiration date {batch.ExpirationDate:yyyy-MM-dd}, not {line.ExpirationDate:yyyy-MM-dd}.");
                if (batch.Status is BatchStatus.Expired or BatchStatus.Removed)
                    throw new BusinessRuleException($"Batch {batchNumber} was already marked {batch.Status} and cannot receive new stock.");

                batch.QuantityReceived += line.Quantity;
                batch.QuantityOnHand += line.Quantity;
                batch.Status = BatchStatus.Active;
            }

            await _inventory.AddMovementAsync(new StockMovement
            {
                MedicineId = line.MedicineId,
                Batch = batch,
                MovementType = MovementType.Receipt,
                QuantityChange = line.Quantity,
                Reason = $"Supply {request.SupplyReference}",
                PerformedBy = _currentUser.UserName,
                OccurredAt = now
            }, cancellationToken);

            if (medicinesWithItem.Add(line.MedicineId) && await _inventory.GetItemAsync(line.MedicineId, cancellationToken) is null)
            {
                await _inventory.AddItemAsync(new InventoryItem
                {
                    MedicineId = line.MedicineId,
                    MinimumStockLevel = _options.DefaultMinimumStockLevel
                }, cancellationToken);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
