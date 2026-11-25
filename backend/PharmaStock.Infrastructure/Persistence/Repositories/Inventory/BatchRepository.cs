using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Infrastructure.Persistence.Repositories.Inventory;

public class BatchRepository : IBatchRepository
{
    private readonly AppDbContext _db;

    public BatchRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Batch?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Set<Batch>().FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<Batch?> FindAsync(int medicineId, string batchNumber, CancellationToken cancellationToken = default) =>
        _db.Set<Batch>().FirstOrDefaultAsync(b => b.MedicineId == medicineId && b.BatchNumber == batchNumber, cancellationToken);

    public async Task<IReadOnlyList<Batch>> GetByMedicineAsync(int medicineId, CancellationToken cancellationToken = default) =>
        await _db.Set<Batch>()
            .AsNoTracking()
            .Where(b => b.MedicineId == medicineId)
            .OrderBy(b => b.ExpirationDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Batch>> GetWithStockAsync(int? medicineId = null, CancellationToken cancellationToken = default)
    {
        var batches = _db.Set<Batch>()
            .Where(b => b.QuantityOnHand > 0 && (b.Status == BatchStatus.Active || b.Status == BatchStatus.Expired));

        if (medicineId is not null)
            batches = batches.Where(b => b.MedicineId == medicineId);

        return await batches.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Batch>> SearchAsync(BatchQuery query, CancellationToken cancellationToken = default)
    {
        var batches = _db.Set<Batch>().AsNoTracking();

        if (query.MedicineId is not null)
            batches = batches.Where(b => b.MedicineId == query.MedicineId);
        if (query.Status is not null)
            batches = batches.Where(b => b.Status == query.Status);
        if (!string.IsNullOrWhiteSpace(query.Search))
            batches = batches.Where(b => b.BatchNumber.Contains(query.Search.Trim()));

        return await batches
            .OrderBy(b => b.ExpirationDate)
            .ThenBy(b => b.BatchNumber)
            .Take(500)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Batch>> GetExpiringAsync(DateOnly from, DateOnly until, CancellationToken cancellationToken = default) =>
        await _db.Set<Batch>()
            .AsNoTracking()
            .Where(b => b.Status == BatchStatus.Active
                        && b.QuantityOnHand > 0
                        && b.ExpirationDate >= from
                        && b.ExpirationDate <= until)
            .OrderBy(b => b.ExpirationDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Batch>> GetPastExpirationAsync(DateOnly today, CancellationToken cancellationToken = default) =>
        await _db.Set<Batch>()
            .Where(b => b.QuantityOnHand > 0
                        && (b.Status == BatchStatus.Active || b.Status == BatchStatus.Expired)
                        && b.ExpirationDate < today)
            .OrderBy(b => b.ExpirationDate)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Batch batch, CancellationToken cancellationToken = default) =>
        await _db.Set<Batch>().AddAsync(batch, cancellationToken);
}
