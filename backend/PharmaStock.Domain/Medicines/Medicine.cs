using PharmaStock.Domain.Common;

namespace PharmaStock.Domain.Medicines;

public class Medicine : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string ActiveIngredient { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Manufacturer { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public DosageForm DosageForm { get; set; }
    public string Strength { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool RequiresPrescription { get; set; }
    public bool IsActive { get; set; } = true;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
