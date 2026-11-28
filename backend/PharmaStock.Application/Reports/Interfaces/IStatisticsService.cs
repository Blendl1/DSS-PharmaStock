using PharmaStock.Application.Reports.Dtos;

namespace PharmaStock.Application.Reports.Interfaces;

public interface IStatisticsService
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);

    /// <summary>Twelve entries, one per month of the given year (Period = 1..12).</summary>
    Task<IReadOnlyList<PeriodStatisticsDto>> GetMonthlyAsync(int year, CancellationToken cancellationToken = default);

    /// <summary>One entry per year that has data, up to the current year (Period = year).</summary>
    Task<IReadOnlyList<PeriodStatisticsDto>> GetYearlyAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoryStockDto>> GetStockByCategoryAsync(CancellationToken cancellationToken = default);
}
