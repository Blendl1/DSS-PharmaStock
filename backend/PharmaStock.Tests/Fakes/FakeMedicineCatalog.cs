using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Tests.Fakes;

/// <summary>
/// Stand-in for the Medicine Catalog module. Supply, Inventory and Reports developers can
/// register this in DI while the real catalog is not merged yet.
/// </summary>
public class FakeMedicineCatalog : IMedicineCatalog
{
    private readonly List<MedicineSummaryDto> _medicines = [];

    public FakeMedicineCatalog Add(int id, string name, int categoryId = 1, string categoryName = "General", bool isActive = true)
    {
        _medicines.Add(new MedicineSummaryDto(id, name, "10 mg", DosageForm.Tablet, null, categoryId, categoryName, 5m, isActive));
        return this;
    }

    public Task<MedicineSummaryDto?> GetByIdAsync(int medicineId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_medicines.FirstOrDefault(m => m.Id == medicineId));

    public Task<IReadOnlyList<MedicineSummaryDto>> GetByIdsAsync(IEnumerable<int> medicineIds, CancellationToken cancellationToken = default)
    {
        var ids = medicineIds.ToHashSet();
        return Task.FromResult<IReadOnlyList<MedicineSummaryDto>>(_medicines.Where(m => ids.Contains(m.Id)).ToList());
    }

    public Task<IReadOnlyList<MedicineSummaryDto>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<MedicineSummaryDto>>(_medicines.Where(m => includeInactive || m.IsActive).ToList());
}
