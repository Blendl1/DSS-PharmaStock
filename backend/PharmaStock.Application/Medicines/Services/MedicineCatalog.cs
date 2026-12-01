using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Medicines.Interfaces;

namespace PharmaStock.Application.Medicines.Services;

/// <summary>Implementation of the catalog contract that other modules depend on.</summary>
public class MedicineCatalog : IMedicineCatalog
{
    private readonly IMedicineRepository _medicines;

    public MedicineCatalog(IMedicineRepository medicines)
    {
        _medicines = medicines;
    }

    public async Task<MedicineSummaryDto?> GetByIdAsync(int medicineId, CancellationToken cancellationToken = default)
    {
        var medicine = await _medicines.GetByIdAsync(medicineId, cancellationToken);
        return medicine?.ToSummary();
    }

    public async Task<IReadOnlyList<MedicineSummaryDto>> GetByIdsAsync(IEnumerable<int> medicineIds, CancellationToken cancellationToken = default)
    {
        var ids = medicineIds.Distinct().ToList();
        if (ids.Count == 0)
            return [];

        var medicines = await _medicines.GetByIdsAsync(ids, cancellationToken);
        return medicines.Select(m => m.ToSummary()).ToList();
    }

    public async Task<IReadOnlyList<MedicineSummaryDto>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        var medicines = await _medicines.GetAllAsync(includeInactive, cancellationToken);
        return medicines.Select(m => m.ToSummary()).ToList();
    }
}
