using PharmaStock.Domain.Common;

namespace PharmaStock.Domain.Inventory;

public class Batch : AuditableEntity
{
    public int MedicineId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateOnly ExpirationDate { get; set; }
    public int QuantityReceived { get; set; }
    public int QuantityOnHand { get; set; }
    public decimal UnitCost { get; set; }
    public DateTime ReceivedDate { get; set; }
    public BatchStatus Status { get; set; } = BatchStatus.Active;

    // Set when the batch arrived through a supply; null for manually registered stock.
    public int? SupplyItemId { get; set; }

    public byte[]? RowVersion { get; set; }

    public bool IsExpiredOn(DateOnly today) => ExpirationDate < today;

    public bool IsAvailableOn(DateOnly today) =>
        Status == BatchStatus.Active && QuantityOnHand > 0 && !IsExpiredOn(today);

    public int DaysUntilExpiration(DateOnly today) => ExpirationDate.DayNumber - today.DayNumber;

    public void Withdraw(int quantity)
    {
        if (quantity <= 0 || quantity > QuantityOnHand)
            throw new InvalidOperationException($"Cannot withdraw {quantity} units from batch {BatchNumber}.");

        QuantityOnHand -= quantity;
        if (QuantityOnHand == 0)
            Status = BatchStatus.Depleted;
    }
}
