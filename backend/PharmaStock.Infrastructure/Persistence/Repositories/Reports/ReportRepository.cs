using Microsoft.EntityFrameworkCore;
using PharmaStock.Application.Reports.Interfaces;
using PharmaStock.Domain.Reports;

namespace PharmaStock.Infrastructure.Persistence.Repositories.Reports;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _db;

    public ReportRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(GeneratedReport report, CancellationToken cancellationToken = default) =>
        await _db.Set<GeneratedReport>().AddAsync(report, cancellationToken);

    public async Task<IReadOnlyList<GeneratedReport>> GetRecentAsync(int take, CancellationToken cancellationToken = default) =>
        await _db.Set<GeneratedReport>()
            .AsNoTracking()
            .OrderByDescending(r => r.GeneratedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
}
