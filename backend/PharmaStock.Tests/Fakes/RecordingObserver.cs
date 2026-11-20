using PharmaStock.Application.Inventory.Events;

namespace PharmaStock.Tests.Fakes;

public class RecordingObserver : IInventoryObserver
{
    public List<InventoryEvent> Events { get; } = [];

    public Task OnEventAsync(InventoryEvent inventoryEvent, CancellationToken cancellationToken = default)
    {
        Events.Add(inventoryEvent);
        return Task.CompletedTask;
    }
}
