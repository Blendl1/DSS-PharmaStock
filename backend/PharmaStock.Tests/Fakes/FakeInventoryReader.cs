using PharmaStock.Application.Contracts.Inventory;

namespace PharmaStock.Tests.Fakes;

/// <summary>Stand-in for the Inventory module's read contract, used by Reports tests.</summary>
public class FakeInventoryReader : IInventoryReader
{
    public List<StockLevelDto> StockLevels { get; } = [];
    public List<BatchInfoDto> ExpiringBatches { get; } = [];
    public List<BatchInfoDto> ExpiredBatches { get; } = [];
    public List<StockMovementInfoDto> Movements { get; } = [];

    public Task<IReadOnlyList<StockLevelDto>> GetStockLevelsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<StockLevelDto>>(StockLevels);

    public Task<IReadOnlyList<BatchInfoDto>> GetExpiringBatchesAsync(int daysAhead, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<BatchInfoDto>>(ExpiringBatches);

    public Task<IReadOnlyList<BatchInfoDto>> GetExpiredBatchesAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<BatchInfoDto>>(ExpiredBatches);

    public Task<IReadOnlyList<StockMovementInfoDto>> GetMovementsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<StockMovementInfoDto>>(Movements.Where(m => m.OccurredAt >= fromUtc && m.OccurredAt < toUtc).ToList());
}
