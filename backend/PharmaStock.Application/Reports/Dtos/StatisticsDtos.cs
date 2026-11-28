using PharmaStock.Domain.Supplies;

namespace PharmaStock.Application.Reports.Dtos;

public record DashboardDto(
    int TotalMedicines,
    int TotalAvailableStock,
    decimal TotalStockValue,
    int LowStockCount,
    int ExpiringSoonCount,
    int ExpiredBatchCount,
    int PendingSupplies,
    int ExpirationWarningDays,
    IReadOnlyList<RecentSupplyDto> RecentSupplies,
    IReadOnlyList<LowStockItemDto> LowStockItems,
    IReadOnlyList<ExpiringBatchItemDto> ExpiringItems);

public record RecentSupplyDto(
    int Id,
    string ReferenceNumber,
    string SupplierName,
    SupplyStatus Status,
    DateTime Date,
    int ItemCount,
    decimal TotalCost);

public record LowStockItemDto(int MedicineId, string MedicineName, int AvailableQuantity, int MinimumStockLevel);

public record ExpiringBatchItemDto(
    int BatchId,
    int MedicineId,
    string MedicineName,
    string BatchNumber,
    DateOnly ExpirationDate,
    int DaysLeft,
    int Quantity);

public record PeriodStatisticsDto(
    int Period,
    int SuppliesReceived,
    int UnitsReceived,
    decimal SupplyCost,
    int UnitsDispensed,
    int UnitsWrittenOff);

public record CategoryStockDto(int CategoryId, string CategoryName, int MedicineCount, int Units, decimal Value);
