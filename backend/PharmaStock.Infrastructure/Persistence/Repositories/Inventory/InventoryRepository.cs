using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Inventory.Dtos;
using PharmaStock.Application.Inventory.Interfaces;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Infrastructure.Persistence.Repositories.Inventory;

public class InventoryRepository : IInventoryRepository
{
    private readonly AppDbContext _db;

    public InventoryRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<InventoryItem?> GetItemAsync(int medicineId, CancellationToken cancellationToken = default) =>
        _db.Set<InventoryItem>().FirstOrDefaultAsync(i => i.MedicineId == medicineId, cancellationToken);

    public async Task<IReadOnlyList<InventoryItem>> GetItemsAsync(CancellationToken cancellationToken = default) =>
        await _db.Set<InventoryItem>().AsNoTracking().ToListAsync(cancellationToken);

    public async Task AddItemAsync(InventoryItem item, CancellationToken cancellationToken = default) =>
        await _db.Set<InventoryItem>().AddAsync(item, cancellationToken);

    public async Task AddMovementAsync(StockMovement movement, CancellationToken cancellationToken = default) =>
        await _db.Set<StockMovement>().AddAsync(movement, cancellationToken);

    public async Task<(IReadOnlyList<StockMovement> Items, int TotalCount)> SearchMovementsAsync(MovementQuery query, CancellationToken cancellationToken = default)
    {
        var movements = _db.Set<StockMovement>().AsNoTracking().Include(m => m.Batch).AsQueryable();

        if (query.MedicineId is not null)
            movements = movements.Where(m => m.MedicineId == query.MedicineId);
        if (query.Type is not null)
            movements = movements.Where(m => m.MovementType == query.Type);
        if (query.From is { } from)
        {
            var fromDate = from.ToDateTime(TimeOnly.MinValue);
            movements = movements.Where(m => m.OccurredAt >= fromDate);
        }
        if (query.To is { } to)
        {
            var toDate = to.AddDays(1).ToDateTime(TimeOnly.MinValue);
            movements = movements.Where(m => m.OccurredAt < toDate);
        }

        var total = await movements.CountAsync(cancellationToken);
        var items = await movements
            .OrderByDescending(m => m.OccurredAt)
            .ThenByDescending(m => m.Id)
            .Skip(query.Skip)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<IReadOnlyList<StockMovement>> GetMovementsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default) =>
        await _db.Set<StockMovement>()
            .AsNoTracking()
            .Where(m => m.OccurredAt >= fromUtc && m.OccurredAt < toUtc)
            .ToListAsync(cancellationToken);
}
