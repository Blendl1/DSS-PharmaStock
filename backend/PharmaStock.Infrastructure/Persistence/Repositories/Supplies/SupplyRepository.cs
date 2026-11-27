using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Supplies.Dtos;
using PharmaStock.Application.Supplies.Interfaces;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Infrastructure.Persistence.Repositories.Supplies;

public class SupplyRepository : ISupplyRepository
{
    private readonly AppDbContext _db;

    public SupplyRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IReadOnlyList<Supply> Items, int TotalCount)> SearchAsync(SupplyQuery query, CancellationToken cancellationToken = default)
    {
        var supplies = WithDetails().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            supplies = supplies.Where(s => s.ReferenceNumber.Contains(term) || s.Supplier.Name.Contains(term));
        }

        if (query.SupplierId is not null)
            supplies = supplies.Where(s => s.SupplierId == query.SupplierId);
        if (query.Status is not null)
            supplies = supplies.Where(s => s.Status == query.Status);
        if (query.MedicineId is not null)
            supplies = supplies.Where(s => s.Items.Any(i => i.MedicineId == query.MedicineId));
        if (query.From is { } from)
        {
            var fromDate = from.ToDateTime(TimeOnly.MinValue);
            supplies = supplies.Where(s => s.OrderDate >= fromDate);
        }
        if (query.To is { } to)
        {
            var toDate = to.AddDays(1).ToDateTime(TimeOnly.MinValue);
            supplies = supplies.Where(s => s.OrderDate < toDate);
        }

        var total = await supplies.CountAsync(cancellationToken);
        var items = await supplies
            .OrderByDescending(s => s.OrderDate)
            .ThenByDescending(s => s.Id)
            .Skip(query.Skip)
            .Take(query.PageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public Task<Supply?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        WithDetails().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Supply>> GetInRangeAsync(DateTime? fromUtc, DateTime? toUtc, int? supplierId, CancellationToken cancellationToken = default)
    {
        var supplies = WithDetails().AsNoTracking();

        if (supplierId is not null)
            supplies = supplies.Where(s => s.SupplierId == supplierId);
        if (fromUtc is not null)
            supplies = supplies.Where(s => (s.ReceivedDate ?? s.OrderDate) >= fromUtc);
        if (toUtc is not null)
            supplies = supplies.Where(s => (s.ReceivedDate ?? s.OrderDate) < toUtc);

        return await supplies.OrderBy(s => s.OrderDate).AsSplitQuery().ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Supply>> GetRecentAsync(int count, CancellationToken cancellationToken = default) =>
        await WithDetails()
            .AsNoTracking()
            .Where(s => s.Status != SupplyStatus.Cancelled)
            .OrderByDescending(s => s.ReceivedDate ?? s.OrderDate)
            .ThenByDescending(s => s.Id)
            .Take(count)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

    public Task<bool> AnyForSupplierAsync(int supplierId, CancellationToken cancellationToken = default) =>
        _db.Set<Supply>().AnyAsync(s => s.SupplierId == supplierId, cancellationToken);

    public Task<int> CountByReferencePrefixAsync(string prefix, CancellationToken cancellationToken = default) =>
        _db.Set<Supply>().CountAsync(s => s.ReferenceNumber.StartsWith(prefix), cancellationToken);

    public async Task AddAsync(Supply supply, CancellationToken cancellationToken = default) =>
        await _db.Set<Supply>().AddAsync(supply, cancellationToken);

    public void RemoveItems(IEnumerable<SupplyItem> items) => _db.Set<SupplyItem>().RemoveRange(items);

    private IQueryable<Supply> WithDetails() =>
        _db.Set<Supply>().Include(s => s.Supplier).Include(s => s.Items);
}
