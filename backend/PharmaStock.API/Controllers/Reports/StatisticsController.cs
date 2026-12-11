using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Application.Reports.Interfaces;

namespace PharmaStock.API.Controllers.Reports;

[ApiController]
[Route("api/statistics")]
[Authorize]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _statistics;
    private readonly TimeProvider _time;

    public StatisticsController(IStatisticsService statistics, TimeProvider time)
    {
        _statistics = statistics;
        _time = time;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> GetDashboard(CancellationToken cancellationToken) =>
        Ok(await _statistics.GetDashboardAsync(cancellationToken));

    [HttpGet("monthly")]
    public async Task<ActionResult<IReadOnlyList<PeriodStatisticsDto>>> GetMonthly([FromQuery] int? year, CancellationToken cancellationToken)
    {
        var selectedYear = year ?? _time.GetLocalNow().Year;
        if (selectedYear is < 2000 or > 2100)
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["year"] = ["Year must be between 2000 and 2100."] }));

        return Ok(await _statistics.GetMonthlyAsync(selectedYear, cancellationToken));
    }

    [HttpGet("yearly")]
    public async Task<ActionResult<IReadOnlyList<PeriodStatisticsDto>>> GetYearly(CancellationToken cancellationToken) =>
        Ok(await _statistics.GetYearlyAsync(cancellationToken));

    [HttpGet("stock-by-category")]
    public async Task<ActionResult<IReadOnlyList<CategoryStockDto>>> GetStockByCategory(CancellationToken cancellationToken) =>
        Ok(await _statistics.GetStockByCategoryAsync(cancellationToken));
}
