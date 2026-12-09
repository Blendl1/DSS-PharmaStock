using PharmaStock.Application.Common;
using PharmaStock.Application.Common.Exceptions;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Application.Reports.Interfaces;
using PharmaStock.Domain.Reports;

namespace PharmaStock.Application.Reports.Services;

public class ReportService : IReportService
{
    private readonly ReportFactory _factory;
    private readonly IReportRepository _reports;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;

    public ReportService(ReportFactory factory, IReportRepository reports, IUnitOfWork unitOfWork, ICurrentUser currentUser, TimeProvider time)
    {
        _factory = factory;
        _reports = reports;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _time = time;
    }

    public IReadOnlyList<ReportTypeInfoDto> GetReportTypes() => _factory.AvailableReports;

    public async Task<ReportResult> GenerateAsync(ReportType type, ReportFilter filter, CancellationToken cancellationToken = default)
    {
        Validate(filter);
        var report = await _factory.Create(type).GenerateAsync(filter, cancellationToken);
        await LogAsync(report, "View", cancellationToken);
        return report;
    }

    public async Task<CsvExport> ExportCsvAsync(ReportType type, ReportFilter filter, CancellationToken cancellationToken = default)
    {
        Validate(filter);
        var report = await _factory.Create(type).GenerateAsync(filter, cancellationToken);
        await LogAsync(report, "CSV", cancellationToken);

        var fileName = $"pharmastock-{type.ToString().ToLowerInvariant()}-{_time.Today():yyyyMMdd}.csv";
        return new CsvExport(fileName, CsvReportWriter.Write(report));
    }

    public async Task<IReadOnlyList<GeneratedReportDto>> GetHistoryAsync(int take, CancellationToken cancellationToken = default)
    {
        var history = await _reports.GetRecentAsync(Math.Clamp(take, 1, 100), cancellationToken);
        return history
            .Select(r => new GeneratedReportDto(r.Id, r.ReportType, r.Title, r.Parameters, r.RowCount, r.Format, r.GeneratedBy, r.GeneratedAt))
            .ToList();
    }

    private static void Validate(ReportFilter filter)
    {
        if (filter.From is { } from && filter.To is { } to && from > to)
            throw new ValidationException(nameof(ReportFilter.From), "The start date must be on or before the end date.");
        if (filter.DaysAhead is < 1 or > 365)
            throw new ValidationException(nameof(ReportFilter.DaysAhead), "Days ahead must be between 1 and 365.");
    }

    private async Task LogAsync(ReportResult report, string format, CancellationToken cancellationToken)
    {
        await _reports.AddAsync(new GeneratedReport
        {
            ReportType = report.Type,
            Title = report.Title,
            Parameters = report.FilterDescription.Length > 300 ? report.FilterDescription[..300] : report.FilterDescription,
            RowCount = report.Rows.Count,
            Format = format,
            GeneratedBy = _currentUser.UserName,
            GeneratedAt = report.GeneratedAt
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
