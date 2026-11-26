using PharmaStock.Application.Supplies.Dtos;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Application.Supplies.Interfaces;

public interface ISupplyRepository
{
    /// <summary>Results include the supplier and the items.</summary>
    Task<(IReadOnlyList<Supply> Items, int TotalCount)> SearchAsync(SupplyQuery query, CancellationToken cancellationToken = default);

    /// <summary>Loads the supply with its supplier and items.</summary>
    Task<Supply?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Supply>> GetInRangeAsync(DateTime? fromUtc, DateTime? toUtc, int? supplierId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Supply>> GetRecentAsync(int count, CancellationToken cancellationToken = default);

    Task<bool> AnyForSupplierAsync(int supplierId, CancellationToken cancellationToken = default);

    Task<int> CountByReferencePrefixAsync(string prefix, CancellationToken cancellationToken = default);

    Task AddAsync(Supply supply, CancellationToken cancellationToken = default);

    void RemoveItems(IEnumerable<SupplyItem> items);
}
