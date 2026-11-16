using PharmaStock.Domain.Supplies;

namespace PharmaStock.Application.Contracts.Supplies;

/// <summary>
/// Read-only view of supplies, provided by the Supply module for the Reports module.
/// </summary>
public interface ISupplyReader
{
    /// <summary>
    /// Supplies whose order date (or received date, if received) falls inside the range.
    /// Null bounds are open.
    /// </summary>
    Task<IReadOnlyList<SupplyInfoDto>> GetSuppliesAsync(DateTime? fromUtc, DateTime? toUtc, int? supplierId = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplyInfoDto>> GetRecentSuppliesAsync(int count, CancellationToken cancellationToken = default);
}

public record SupplyInfoDto(
    int SupplyId,
    string ReferenceNumber,
    int SupplierId,
    string SupplierName,
    SupplyStatus Status,
    DateTime OrderDate,
    DateTime? ReceivedDate,
    IReadOnlyList<SupplyItemInfoDto> Items)
{
    public decimal TotalCost => Items.Sum(i => i.Quantity * i.UnitCost);
    public int TotalQuantity => Items.Sum(i => i.Quantity);
}

/// <summary>Quantity is the received quantity for received supplies, otherwise the ordered one.</summary>
public record SupplyItemInfoDto(int MedicineId, int Quantity, decimal UnitCost);
