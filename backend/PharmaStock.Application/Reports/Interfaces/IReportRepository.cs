using PharmaStock.Domain.Reports;

namespace PharmaStock.Application.Reports.Interfaces;

public interface IReportRepository
{
    Task AddAsync(GeneratedReport report, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GeneratedReport>> GetRecentAsync(int take, CancellationToken cancellationToken = default);
}
