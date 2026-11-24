using System.ComponentModel.DataAnnotations;

namespace PharmaStock.Application.Medicines.Dtos;

public record CategoryDto(int Id, string Name, string? Description, int MedicineCount);

public class SaveCategoryRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}
