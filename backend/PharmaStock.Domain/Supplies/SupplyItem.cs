namespace PharmaStock.Domain.Supplies;

public class SupplyItem
{
    public int Id { get; set; }

    public int SupplyId { get; set; }
    public Supply Supply { get; set; } = null!;

    public int MedicineId { get; set; }
    public int OrderedQuantity { get; set; }
    public int? ReceivedQuantity { get; set; }
    public decimal UnitCost { get; set; }

    // Filled in when the delivery arrives.
    public string? BatchNumber { get; set; }
    public DateOnly? ExpirationDate { get; set; }

    public int EffectiveQuantity => ReceivedQuantity ?? OrderedQuantity;

    public decimal LineTotal => EffectiveQuantity * UnitCost;
}
