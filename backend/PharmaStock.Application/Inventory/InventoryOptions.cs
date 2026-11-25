namespace PharmaStock.Application.Inventory;

public class InventoryOptions
{
    public const string SectionName = "Inventory";

    /// <summary>Batches expiring within this many days produce "expiring soon" warnings.</summary>
    public int ExpirationWarningDays { get; set; } = 30;

    /// <summary>Used for medicines that do not have their own threshold yet.</summary>
    public int DefaultMinimumStockLevel { get; set; } = 10;

    public int ExpirationCheckIntervalHours { get; set; } = 24;
}
