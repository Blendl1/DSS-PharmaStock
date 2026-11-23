using PharmaStock.Domain.Common;

namespace PharmaStock.Domain.Inventory;

/// <summary>
/// Per-medicine stock settings. The quantity itself is not stored here: it is always
/// calculated from the medicine's available batches so the two can never disagree.
/// </summary>
public class InventoryItem : AuditableEntity
{
    public int MedicineId { get; set; }
    public int MinimumStockLevel { get; set; }
    public string? StorageLocation { get; set; }
}
