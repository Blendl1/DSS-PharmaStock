namespace PharmaStock.Application.Contracts.Medicines;

public interface IMedicineCatalog
{
    Task<MedicineSummaryDto?> GetByIdAsync(
        int medicineId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MedicineSummaryDto>> GetByIdsAsync(
        IEnumerable<int> medicineIds,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MedicineSummaryDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default);
}