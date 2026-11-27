using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Supplies.Interfaces;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Infrastructure.Persistence.Repositories.Supplies;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _db;

    public SupplierRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Supplier>> GetAllAsync(string? search, bool includeInactive, CancellationToken cancellationToken = default)
    {
        var suppliers = _db.Set<Supplier>().AsNoTracking().Where(s => includeInactive || s.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            suppliers = suppliers.Where(s =>
                s.Name.Contains(term)
                || (s.ContactPerson != null && s.ContactPerson.Contains(term))
                || (s.Email != null && s.Email.Contains(term)));
        }

        return await suppliers.OrderBy(s => s.Name).ToListAsync(cancellationToken);
    }

    public Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Set<Supplier>().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, int? excludeSupplierId, CancellationToken cancellationToken = default) =>
        _db.Set<Supplier>().AnyAsync(s => s.Name == name && s.Id != excludeSupplierId, cancellationToken);

    public async Task AddAsync(Supplier supplier, CancellationToken cancellationToken = default) =>
        await _db.Set<Supplier>().AddAsync(supplier, cancellationToken);

    public void Remove(Supplier supplier) => _db.Set<Supplier>().Remove(supplier);
}
