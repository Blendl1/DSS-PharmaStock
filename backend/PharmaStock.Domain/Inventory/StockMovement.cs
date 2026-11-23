namespace PharmaStock.Domain.Inventory;

public class StockMovement
{
    public int Id { get; set; }
    public int MedicineId { get; set; }

    public int BatchId { get; set; }
    public Batch Batch { get; set; } = null!;

    public MovementType MovementType { get; set; }

    // Positive for stock coming in, negative for stock going out.
    public int QuantityChange { get; set; }

    public string? Reason { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
}
