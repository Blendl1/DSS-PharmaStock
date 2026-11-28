using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Domain.Reports;

namespace PharmaStock.Application.Reports.Interfaces;

public interface IReportService
{
    IReadOnlyList<ReportTypeInfoDto> GetReportTypes();

    Task<ReportResult> GenerateAsync(ReportType type, ReportFilter filter, CancellationToken cancellationToken = default);

    Task<CsvExport> ExportCsvAsync(ReportType type, ReportFilter filter, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GeneratedReportDto>> GetHistoryAsync(int take, CancellationToken cancellationToken = default);
}
