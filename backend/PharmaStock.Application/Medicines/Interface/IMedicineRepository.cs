using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Application.Medicines.Interfaces;

public interface IMedicineRepository
{
    Task<(IReadOnlyList<Medicine> Items, int TotalCount)> SearchAsync(MedicineQuery query, CancellationToken cancellationToken = default);

    /// <summary>Loads the medicine together with its category.</summary>
    Task<Medicine?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Medicine>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Medicine>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default);

    Task<bool> BarcodeExistsAsync(string barcode, int? excludeMedicineId, CancellationToken cancellationToken = default);

    /// <summary>
    /// True if any batch or supply item points at the medicine. Checked at the data level
    /// only, so the catalog does not depend on the Supply or Inventory modules.
    /// </summary>
    Task<bool> HasDependentRecordsAsync(int medicineId, CancellationToken cancellationToken = default);

    Task AddAsync(Medicine medicine, CancellationToken cancellationToken = default);

    void Remove(Medicine medicine);
}
