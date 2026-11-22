using PharmaStock.Domain.Common;

namespace PharmaStock.Domain.Supplies;

public class Supply : AuditableEntity
{
    public string ReferenceNumber { get; set; } = string.Empty;
    public SupplyStatus Status { get; set; } = SupplyStatus.Ordered;
    public DateTime OrderDate { get; set; }
    public DateOnly? ExpectedDeliveryDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    public string? Notes { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? ReceivedBy { get; set; }

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public ICollection<SupplyItem> Items { get; set; } = new List<SupplyItem>();

    public bool IsEditable => Status == SupplyStatus.Ordered;

    public decimal TotalCost => Items.Sum(i => i.LineTotal);
}
