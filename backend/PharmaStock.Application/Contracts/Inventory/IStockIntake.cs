namespace PharmaStock.Application.Contracts.Inventory;

/// <summary>
/// Provided by the Inventory module. The Supply module calls it when a delivery is
/// received, so new batches enter stock without Supply knowing how batches are stored.
/// </summary>
public interface IStockIntake
{
    Task RegisterSupplyAsync(StockIntakeRequest request, CancellationToken cancellationToken = default);
}

public record StockIntakeRequest(int SupplyId, string SupplyReference, IReadOnlyList<StockIntakeItem> Items);

public record StockIntakeItem(
    int SupplyItemId,
    int MedicineId,
    string BatchNumber,
    DateOnly ExpirationDate,
    int Quantity,
    decimal UnitCost);
