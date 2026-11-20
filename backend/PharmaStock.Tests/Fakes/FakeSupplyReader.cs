using PharmaStock.Application.Contracts.Supplies;

namespace PharmaStock.Tests.Fakes;

/// <summary>Stand-in for the Supply module's read contract, used by Reports tests.</summary>
public class FakeSupplyReader : ISupplyReader
{
    public List<SupplyInfoDto> Supplies { get; } = [];

    public Task<IReadOnlyList<SupplyInfoDto>> GetSuppliesAsync(DateTime? fromUtc, DateTime? toUtc, int? supplierId = null, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<SupplyInfoDto>>(Supplies
            .Where(s => supplierId is null || s.SupplierId == supplierId)
            .Where(s => fromUtc is null || (s.ReceivedDate ?? s.OrderDate) >= fromUtc)
            .Where(s => toUtc is null || (s.ReceivedDate ?? s.OrderDate) < toUtc)
            .ToList());

    public Task<IReadOnlyList<SupplyInfoDto>> GetRecentSuppliesAsync(int count, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<SupplyInfoDto>>(Supplies.Take(count).ToList());
}
