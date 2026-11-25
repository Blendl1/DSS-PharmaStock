using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Interfaces;

public interface IBatchRepository
{
    Task<Batch?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Batch?> FindAsync(int medicineId, string batchNumber, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Batch>> GetByMedicineAsync(int medicineId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Batches that still have units on the shelf (status Active or Expired, quantity above 0),
    /// optionally for a single medicine.
    /// </summary>
    Task<IReadOnlyList<Batch>> GetWithStockAsync(int? medicineId = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Batch>> SearchAsync(BatchQuery query, CancellationToken cancellationToken = default);

    /// <summary>Active batches with stock whose expiration date is between the two dates (inclusive).</summary>
    Task<IReadOnlyList<Batch>> GetExpiringAsync(DateOnly from, DateOnly until, CancellationToken cancellationToken = default);

    /// <summary>Batches with stock whose expiration date is before the given day.</summary>
    Task<IReadOnlyList<Batch>> GetPastExpirationAsync(DateOnly today, CancellationToken cancellationToken = default);

    Task AddAsync(Batch batch, CancellationToken cancellationToken = default);
}
