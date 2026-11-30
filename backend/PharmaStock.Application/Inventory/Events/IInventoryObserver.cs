namespace PharmaStock.Application.Inventory.Events;

/// <summary>Observer role of the Observer pattern.</summary>
public interface IInventoryObserver
{
    Task OnEventAsync(InventoryEvent inventoryEvent, CancellationToken cancellationToken = default);
}
