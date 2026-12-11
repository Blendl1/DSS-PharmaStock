using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaStock.Application.Auth;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Application.Reports.Interfaces;
using PharmaStock.Domain.Reports;

namespace PharmaStock.API.Controllers.Reports;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = Roles.Managers)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reports;

    public ReportsController(IReportService reports)
    {
        _reports = reports;
    }

    [HttpGet("types")]
    public ActionResult<IReadOnlyList<ReportTypeInfoDto>> GetTypes() => Ok(_reports.GetReportTypes());

    [HttpGet("history")]
    public async Task<ActionResult<IReadOnlyList<GeneratedReportDto>>> GetHistory([FromQuery] int take = 20, CancellationToken cancellationToken = default) =>
        Ok(await _reports.GetHistoryAsync(take, cancellationToken));

    [HttpGet("{type}")]
    public async Task<ActionResult<ReportResult>> Generate(ReportType type, [FromQuery] ReportFilter filter, CancellationToken cancellationToken) =>
        Ok(await _reports.GenerateAsync(type, filter, cancellationToken));

    [HttpGet("{type}/csv")]
    public async Task<IActionResult> ExportCsv(ReportType type, [FromQuery] ReportFilter filter, CancellationToken cancellationToken)
    {
        var export = await _reports.ExportCsvAsync(type, filter, cancellationToken);
        return File(export.Content, "text/csv", export.FileName);
    }
}
