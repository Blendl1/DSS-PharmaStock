using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Domain.Reports;

namespace PharmaStock.Application.Reports.Generators;

/// <summary>Product role of the Factory pattern: every report type has one generator.</summary>
public interface IReportGenerator
{
    ReportType Type { get; }

    string Title { get; }

    Task<ReportResult> GenerateAsync(ReportFilter filter, CancellationToken cancellationToken = default);
}
