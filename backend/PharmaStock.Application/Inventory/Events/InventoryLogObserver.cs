using Microsoft.Extensions.Logging;

namespace PharmaStock.Application.Inventory.Events;

/// <summary>Writes inventory events to the application log for operators.</summary>
public class InventoryLogObserver : IInventoryObserver
{
    private readonly ILogger<InventoryLogObserver> _logger;

    public InventoryLogObserver(ILogger<InventoryLogObserver> logger)
    {
        _logger = logger;
    }

    public Task OnEventAsync(InventoryEvent inventoryEvent, CancellationToken cancellationToken = default)
    {
        switch (inventoryEvent)
        {
            case LowStockDetectedEvent e:
                _logger.LogWarning("Low stock: {Medicine} has {Available} units (minimum {Minimum})",
                    e.MedicineName, e.AvailableQuantity, e.MinimumStockLevel);
                break;
            case BatchExpiringSoonEvent e:
                _logger.LogInformation("Batch {Batch} of {Medicine} expires on {Date} ({Days} days)",
                    e.BatchNumber, e.MedicineName, e.ExpirationDate, e.DaysLeft);
                break;
            case BatchExpiredEvent e:
                _logger.LogWarning("Batch {Batch} of {Medicine} expired on {Date} with {Quantity} units left",
                    e.BatchNumber, e.MedicineName, e.ExpirationDate, e.Quantity);
                break;
        }

        return Task.CompletedTask;
    }
}
