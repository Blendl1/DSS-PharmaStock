using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Medicines.Dtos;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Application.Medicines;

internal static class MedicineMappings
{
    public static MedicineDto ToDto(this Medicine m) => new(
        m.Id,
        m.Name,
        m.ActiveIngredient,
        m.Description,
        m.Manufacturer,
        m.Barcode,
        m.DosageForm,
        m.Strength,
        m.UnitPrice,
        m.RequiresPrescription,
        m.IsActive,
        m.CategoryId,
        m.Category?.Name ?? string.Empty,
        m.CreatedAt,
        m.UpdatedAt);

    public static MedicineSummaryDto ToSummary(this Medicine m) => new(
        m.Id,
        m.Name,
        m.Strength,
        m.DosageForm,
        m.Barcode,
        m.CategoryId,
        m.Category?.Name ?? string.Empty,
        m.UnitPrice,
        m.IsActive);

    public static void Apply(this SaveMedicineRequest request, Medicine medicine)
    {
        medicine.Name = request.Name.Trim();
        medicine.ActiveIngredient = request.ActiveIngredient.Trim();
        medicine.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        medicine.Manufacturer = request.Manufacturer.Trim();
        medicine.Barcode = string.IsNullOrWhiteSpace(request.Barcode) ? null : request.Barcode.Trim();
        medicine.DosageForm = request.DosageForm;
        medicine.Strength = request.Strength.Trim();
        medicine.UnitPrice = request.UnitPrice;
        medicine.RequiresPrescription = request.RequiresPrescription;
        medicine.IsActive = request.IsActive;
        medicine.CategoryId = request.CategoryId;
    }
}
