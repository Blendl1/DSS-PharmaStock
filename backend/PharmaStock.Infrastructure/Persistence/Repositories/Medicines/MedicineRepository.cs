using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Application.Medicines.Interfaces;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Medicines;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Infrastructure.Persistence.Repositories.Medicines;

public class MedicineRepository : IMedicineRepository
{
    private readonly AppDbContext _db;

    public MedicineRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IReadOnlyList<Medicine> Items, int TotalCount)> SearchAsync(MedicineQuery query, CancellationToken cancellationToken = default)
    {
        var medicines = _db.Set<Medicine>().AsNoTracking().Include(m => m.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            medicines = medicines.Where(m =>
                m.Name.Contains(term)
                || m.ActiveIngredient.Contains(term)
                || m.Manufacturer.Contains(term)
                || (m.Barcode != null && m.Barcode.Contains(term)));
        }

        if (query.CategoryId is not null)
            medicines = medicines.Where(m => m.CategoryId == query.CategoryId);
        if (query.IsActive is not null)
            medicines = medicines.Where(m => m.IsActive == query.IsActive);
        if (query.RequiresPrescription is not null)
            medicines = medicines.Where(m => m.RequiresPrescription == query.RequiresPrescription);
        if (query.DosageForm is not null)
            medicines = medicines.Where(m => m.DosageForm == query.DosageForm);

        var total = await medicines.CountAsync(cancellationToken);
        var items = await medicines
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Strength)
            .Skip(query.Skip)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public Task<Medicine?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Set<Medicine>().Include(m => m.Category).FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Medicine>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();
        return await _db.Set<Medicine>()
            .AsNoTracking()
            .Include(m => m.Category)
            .Where(m => idList.Contains(m.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Medicine>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default) =>
        await _db.Set<Medicine>()
            .AsNoTracking()
            .Include(m => m.Category)
            .Where(m => includeInactive || m.IsActive)
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);

    public Task<bool> BarcodeExistsAsync(string barcode, int? excludeMedicineId, CancellationToken cancellationToken = default) =>
        _db.Set<Medicine>().AnyAsync(m => m.Barcode == barcode && m.Id != excludeMedicineId, cancellationToken);

    public async Task<bool> HasDependentRecordsAsync(int medicineId, CancellationToken cancellationToken = default) =>
        await _db.Set<Batch>().AnyAsync(b => b.MedicineId == medicineId, cancellationToken)
        || await _db.Set<SupplyItem>().AnyAsync(i => i.MedicineId == medicineId, cancellationToken);

    public async Task AddAsync(Medicine medicine, CancellationToken cancellationToken = default) =>
        await _db.Set<Medicine>().AddAsync(medicine, cancellationToken);

    public void Remove(Medicine medicine) => _db.Set<Medicine>().Remove(medicine);
}
