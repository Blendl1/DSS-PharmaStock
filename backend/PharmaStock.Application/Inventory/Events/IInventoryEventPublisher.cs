namespace PharmaStock.Application.Inventory.Events;

/// <summary>Subject role of the Observer pattern.</summary>
public interface IInventoryEventPublisher
{
    void Subscribe(IInventoryObserver observer);

    void Unsubscribe(IInventoryObserver observer);

    Task PublishAsync(InventoryEvent inventoryEvent, CancellationToken cancellationToken = default);
}
