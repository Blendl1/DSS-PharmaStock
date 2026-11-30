using Microsoft.Extensions.Logging;

namespace PharmaStock.Application.Inventory.Events;

/// <summary>
/// Keeps the list of observers and notifies each of them about inventory events.
/// Observers registered in DI are subscribed automatically.
/// </summary>
public class InventoryEventPublisher : IInventoryEventPublisher
{
    private readonly List<IInventoryObserver> _observers;
    private readonly ILogger<InventoryEventPublisher> _logger;

    public InventoryEventPublisher(IEnumerable<IInventoryObserver> observers, ILogger<InventoryEventPublisher> logger)
    {
        _observers = observers.ToList();
        _logger = logger;
    }

    public void Subscribe(IInventoryObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IInventoryObserver observer) => _observers.Remove(observer);

    public async Task PublishAsync(InventoryEvent inventoryEvent, CancellationToken cancellationToken = default)
    {
        foreach (var observer in _observers.ToList())
        {
            // The stock operation that raised the event has already been saved, so one
            // failing observer must not turn it into an error for the user.
            try
            {
                await observer.OnEventAsync(inventoryEvent, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Observer {Observer} failed to handle {Event}", observer.GetType().Name, inventoryEvent.GetType().Name);
            }
        }
    }
}
