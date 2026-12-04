using PharmaStock.Application.Contracts.Supplies;
using PharmaStock.Application.Supplies.Interfaces;

namespace PharmaStock.Application.Supplies.Services;

/// <summary>Implementation of the read-only supply contract used by the Reports module.</summary>
public class SupplyReader : ISupplyReader
{
    private readonly ISupplyRepository _supplies;

    public SupplyReader(ISupplyRepository supplies)
    {
        _supplies = supplies;
    }

    public async Task<IReadOnlyList<SupplyInfoDto>> GetSuppliesAsync(DateTime? fromUtc, DateTime? toUtc, int? supplierId = null, CancellationToken cancellationToken = default)
    {
        var supplies = await _supplies.GetInRangeAsync(fromUtc, toUtc, supplierId, cancellationToken);
        return supplies.Select(s => s.ToInfo()).ToList();
    }

    public async Task<IReadOnlyList<SupplyInfoDto>> GetRecentSuppliesAsync(int count, CancellationToken cancellationToken = default)
    {
        var supplies = await _supplies.GetRecentAsync(count, cancellationToken);
        return supplies.Select(s => s.ToInfo()).ToList();
    }
}
