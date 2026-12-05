using System.Globalization;
using PharmaStock.Application.Common;
using PharmaStock.Application.Contracts.Medicines;
using PharmaStock.Application.Reports.Dtos;
using PharmaStock.Domain.Reports;

namespace PharmaStock.Application.Reports.Generators;

/// <summary>Small helpers shared by the concrete generators.</summary>
public abstract class ReportGeneratorBase : IReportGenerator
{
    protected readonly TimeProvider Time;

    protected ReportGeneratorBase(TimeProvider time)
    {
        Time = time;
    }

    public abstract ReportType Type { get; }

    public abstract string Title { get; }

    public abstract Task<ReportResult> GenerateAsync(ReportFilter filter, CancellationToken cancellationToken = default);

    protected ReportResult Result(
        string filterDescription,
        IReadOnlyList<ReportColumn> columns,
        IReadOnlyList<Dictionary<string, object?>> rows,
        IReadOnlyList<ReportSummaryItem> summary) =>
        new(Type, Title, filterDescription, Time.UtcNow(), columns, rows, summary);

    protected static string Count(int value) => value.ToString("N0", CultureInfo.InvariantCulture);

    protected static string Money(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);

    protected static IEnumerable<MedicineSummaryDto> InCategory(IEnumerable<MedicineSummaryDto> medicines, int? categoryId) =>
        categoryId is null ? medicines : medicines.Where(m => m.CategoryId == categoryId);

    protected static string DescribeCategory(IReadOnlyCollection<MedicineSummaryDto> medicines, int? categoryId)
    {
        if (categoryId is null)
            return "All categories";
        var name = medicines.FirstOrDefault(m => m.CategoryId == categoryId)?.CategoryName;
        return $"Category: {name ?? $"#{categoryId}"}";
    }

    protected static string DescribePeriod(ReportFilter filter) => (filter.From, filter.To) switch
    {
        (null, null) => "All dates",
        ({ } from, null) => $"From {from:yyyy-MM-dd}",
        (null, { } to) => $"Until {to:yyyy-MM-dd}",
        ({ } from, { } to) => $"{from:yyyy-MM-dd} to {to:yyyy-MM-dd}"
    };
}
