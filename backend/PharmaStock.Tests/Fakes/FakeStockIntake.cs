using PharmaStock.Application.Contracts.Inventory;

namespace PharmaStock.Tests.Fakes;

/// <summary>Stand-in for the Inventory module's intake. Records what the Supply module sent.</summary>
public class FakeStockIntake : IStockIntake
{
    public List<StockIntakeRequest> Received { get; } = [];

    public Task RegisterSupplyAsync(StockIntakeRequest request, CancellationToken cancellationToken = default)
    {
        Received.Add(request);
        return Task.CompletedTask;
    }
}
