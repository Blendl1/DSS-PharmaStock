using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Contracts.Supplies;
using PharmaStock.Application.Supplies.Dtos;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Application.Supplies;

internal static class SupplyMappings
{
    public static SupplierDto ToDto(this Supplier s) =>
        new(s.Id, s.Name, s.ContactPerson, s.Email, s.Phone, s.Address, s.IsActive, s.CreatedAt);

    public static SupplyListItemDto ToListItem(this Supply s) => new(
        s.Id,
        s.ReferenceNumber,
        s.SupplierId,
        s.Supplier?.Name ?? string.Empty,
        s.Status,
        s.OrderDate,
        s.ExpectedDeliveryDate,
        s.ReceivedDate,
        s.Items.Count,
        s.Items.Sum(i => i.EffectiveQuantity),
        s.TotalCost);

    public static SupplyDto ToDto(this Supply s, IReadOnlyDictionary<int, MedicineSummaryDto> medicines) => new(
        s.Id,
        s.ReferenceNumber,
        s.SupplierId,
        s.Supplier?.Name ?? string.Empty,
        s.Status,
        s.OrderDate,
        s.ExpectedDeliveryDate,
        s.ReceivedDate,
        s.Notes,
        s.CreatedBy,
        s.ReceivedBy,
        s.TotalCost,
        s.Items
            .OrderBy(i => i.Id)
            .Select(i => new SupplyItemDto(
                i.Id,
                i.MedicineId,
                medicines.TryGetValue(i.MedicineId, out var m) ? m.DisplayName : $"Medicine #{i.MedicineId}",
                i.OrderedQuantity,
                i.ReceivedQuantity,
                i.UnitCost,
                i.LineTotal,
                i.BatchNumber,
                i.ExpirationDate))
            .ToList());

    public static SupplyInfoDto ToInfo(this Supply s) => new(
        s.Id,
        s.ReferenceNumber,
        s.SupplierId,
        s.Supplier?.Name ?? string.Empty,
        s.Status,
        s.OrderDate,
        s.ReceivedDate,
        s.Items.Select(i => new SupplyItemInfoDto(i.MedicineId, i.EffectiveQuantity, i.UnitCost)).ToList());
}
