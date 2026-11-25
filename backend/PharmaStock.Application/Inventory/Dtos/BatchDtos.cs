using System.ComponentModel.DataAnnotations;
using PharmaStock.Domain.Inventory;

namespace PharmaStock.Application.Inventory.Dtos;

public record BatchDto(
    int Id,
    int MedicineId,
    string MedicineName,
    string BatchNumber,
    DateOnly ExpirationDate,
    int QuantityReceived,
    int QuantityOnHand,
    decimal UnitCost,
    DateTime ReceivedDate,
    BatchStatus Status,
    int DaysUntilExpiration,
    bool IsAvailable,
    bool IsExpired,
    int? SupplyItemId);

public class BatchQuery
{
    public int? MedicineId { get; set; }
    public BatchStatus? Status { get; set; }

    /// <summary>Matches the batch number.</summary>
    public string? Search { get; set; }
}

public class CreateBatchRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a medicine.")]
    public int MedicineId { get; set; }

    [Required, StringLength(50)]
    public string BatchNumber { get; set; } = string.Empty;

    public DateOnly ExpirationDate { get; set; }

    [Range(1, 100_000)]
    public int Quantity { get; set; }

    [Range(0, 1_000_000)]
    public decimal UnitCost { get; set; }

    [StringLength(250)]
    public string? Reason { get; set; }
}

public class AdjustBatchRequest
{
    [Range(0, 100_000)]
    public int NewQuantity { get; set; }

    [Required, StringLength(250)]
    public string Reason { get; set; } = string.Empty;
}

public class RemoveBatchRequest
{
    [StringLength(250)]
    public string? Reason { get; set; }
}

public record ExpirationCheckResultDto(
    int NewlyExpiredBatches,
    int ExpiringSoonBatches,
    int LowStockMedicines,
    DateTime CheckedAt);
