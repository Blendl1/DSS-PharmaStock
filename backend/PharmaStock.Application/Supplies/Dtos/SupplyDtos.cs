using System.ComponentModel.DataAnnotations;
using PharmaStock.Application.Common;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Application.Supplies.Dtos;

public record SupplyListItemDto(
    int Id,
    string ReferenceNumber,
    int SupplierId,
    string SupplierName,
    SupplyStatus Status,
    DateTime OrderDate,
    DateOnly? ExpectedDeliveryDate,
    DateTime? ReceivedDate,
    int ItemCount,
    int TotalQuantity,
    decimal TotalCost);

public record SupplyDto(
    int Id,
    string ReferenceNumber,
    int SupplierId,
    string SupplierName,
    SupplyStatus Status,
    DateTime OrderDate,
    DateOnly? ExpectedDeliveryDate,
    DateTime? ReceivedDate,
    string? Notes,
    string CreatedBy,
    string? ReceivedBy,
    decimal TotalCost,
    IReadOnlyList<SupplyItemDto> Items);

public record SupplyItemDto(
    int Id,
    int MedicineId,
    string MedicineName,
    int OrderedQuantity,
    int? ReceivedQuantity,
    decimal UnitCost,
    decimal LineTotal,
    string? BatchNumber,
    DateOnly? ExpirationDate);

public class SaveSupplyRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a supplier.")]
    public int SupplierId { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateOnly? ExpectedDeliveryDate { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [MinLength(1, ErrorMessage = "A supply needs at least one item.")]
    public List<SupplyItemRequest> Items { get; set; } = [];
}

public class SupplyItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a medicine.")]
    public int MedicineId { get; set; }

    [Range(1, 100_000)]
    public int Quantity { get; set; }

    [Range(0, 1_000_000)]
    public decimal UnitCost { get; set; }
}

public class ReceiveSupplyRequest
{
    public DateTime? ReceivedDate { get; set; }

    [MinLength(1)]
    public List<ReceiveSupplyItemRequest> Items { get; set; } = [];
}

public class ReceiveSupplyItemRequest
{
    public int SupplyItemId { get; set; }

    /// <summary>0 means the item was not delivered.</summary>
    [Range(0, 100_000)]
    public int ReceivedQuantity { get; set; }

    [StringLength(50)]
    public string? BatchNumber { get; set; }

    public DateOnly? ExpirationDate { get; set; }
}

public class SupplyQuery : PagedQuery
{
    /// <summary>Matches the reference number or the supplier name.</summary>
    public string? Search { get; set; }
    public int? SupplierId { get; set; }
    public SupplyStatus? Status { get; set; }
    public int? MedicineId { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
}
