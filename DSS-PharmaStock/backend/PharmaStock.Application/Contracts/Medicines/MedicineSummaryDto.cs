using PharmaStock.Domain.Medicines;

namespace PharmaStock.Application.Contracts.Medicines;

public record MedicineSummaryDto(
    int Id,
    string Name,
    string Strength,
    DosageForm DosageForm,
    string? Barcode,
    int CategoryId,
    string CategoryName,
    decimal UnitPrice,
    bool IsActive)
{
    public string DisplayName => $"{Name} {Strength}";
}