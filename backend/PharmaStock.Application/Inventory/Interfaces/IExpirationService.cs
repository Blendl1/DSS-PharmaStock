using PharmaStock.Application.Inventory.Dtos;

namespace PharmaStock.Application.Inventory.Interfaces;

public interface IExpirationService
{
    Task<IReadOnlyList<BatchDto>> GetExpiringAsync(int? daysAhead, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BatchDto>> GetExpiredAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks batches past their date as Expired and raises expiration and low-stock events.
    /// Runs daily in the background and can also be started by a user.
    /// </summary>
    Task<ExpirationCheckResultDto> RunCheckAsync(CancellationToken cancellationToken = default);

    Task<BatchDto> RemoveExpiredBatchAsync(int batchId, string? reason, CancellationToken cancellationToken = default);

    Task<int> RemoveAllExpiredAsync(CancellationToken cancellationToken = default);
}
