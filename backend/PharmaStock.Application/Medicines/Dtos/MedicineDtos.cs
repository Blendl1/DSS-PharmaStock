using System.ComponentModel.DataAnnotations;
using PharmaStock.Application.Common;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Application.Medicines.Dtos;

public record MedicineDto(
    int Id,
    string Name,
    string ActiveIngredient,
    string? Description,
    string Manufacturer,
    string? Barcode,
    DosageForm DosageForm,
    string Strength,
    decimal UnitPrice,
    bool RequiresPrescription,
    bool IsActive,
    int CategoryId,
    string CategoryName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public class SaveMedicineRequest
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string ActiveIngredient { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required, StringLength(150)]
    public string Manufacturer { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Barcode { get; set; }

    public DosageForm DosageForm { get; set; }

    [Required, StringLength(50)]
    public string Strength { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public decimal UnitPrice { get; set; }

    public bool RequiresPrescription { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    public int CategoryId { get; set; }
}

public class MedicineQuery : PagedQuery
{
    /// <summary>Matches name, active ingredient, manufacturer or barcode.</summary>
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public bool? IsActive { get; set; }
    public bool? RequiresPrescription { get; set; }
    public DosageForm? DosageForm { get; set; }
}
