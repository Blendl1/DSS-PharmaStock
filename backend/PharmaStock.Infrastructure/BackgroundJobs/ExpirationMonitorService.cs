using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PharmaStock.Application.Inventory;
using PharmaStock.Application.Inventory.Interfaces;

namespace PharmaStock.Infrastructure.BackgroundJobs;

/// <summary>
/// Runs the expiration check shortly after start-up and then on a fixed interval, so batches
/// are marked expired and notifications appear even if nobody presses "Run check".
/// </summary>
public class ExpirationMonitorService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpirationMonitorService> _logger;
    private readonly TimeSpan _interval;

    public ExpirationMonitorService(
        IServiceScopeFactory scopeFactory,
        IOptions<InventoryOptions> options,
        ILogger<ExpirationMonitorService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _interval = TimeSpan.FromHours(Math.Max(1, options.Value.ExpirationCheckIntervalHours));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

            using var timer = new PeriodicTimer(_interval);
            do
            {
                await RunCheckAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // Application is shutting down.
        }
    }

    private async Task RunCheckAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var expiration = scope.ServiceProvider.GetRequiredService<IExpirationService>();
            var result = await expiration.RunCheckAsync(stoppingToken);

            _logger.LogInformation(
                "Expiration check finished: {Expired} newly expired, {Expiring} expiring soon, {LowStock} low-stock medicines",
                result.NewlyExpiredBatches, result.ExpiringSoonBatches, result.LowStockMedicines);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Scheduled expiration check failed");
        }
    }
}
