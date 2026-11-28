using System.ComponentModel.DataAnnotations;
using PharmaStock.Domain.Reports;

namespace PharmaStock.Application.Reports.Dtos;

/// <summary>Format tells the frontend and the CSV writer how to display a value.</summary>
public record ReportColumn(string Key, string Header, string Format = ReportColumnFormat.Text);

public static class ReportColumnFormat
{
    public const string Text = "text";
    public const string Number = "number";
    public const string Currency = "currency";
    public const string Date = "date";
}

public record ReportSummaryItem(string Label, string Value);

public record ReportResult(
    ReportType Type,
    string Title,
    string FilterDescription,
    DateTime GeneratedAt,
    IReadOnlyList<ReportColumn> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows,
    IReadOnlyList<ReportSummaryItem> Summary);

public class ReportFilter
{
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public int? CategoryId { get; set; }
    public int? SupplierId { get; set; }

    [Range(1, 365)]
    public int DaysAhead { get; set; } = 30;

    public DateTime? FromUtc => From?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    /// <summary>Exclusive upper bound: the start of the day after <see cref="To"/>.</summary>
    public DateTime? ToUtcExclusive => To?.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}

public record ReportTypeInfoDto(
    ReportType Type,
    string Title,
    string Description,
    bool UsesDateRange,
    bool UsesCategory,
    bool UsesSupplier,
    bool UsesDaysAhead);

public record GeneratedReportDto(
    int Id,
    ReportType ReportType,
    string Title,
    string? Parameters,
    int RowCount,
    string Format,
    string GeneratedBy,
    DateTime GeneratedAt);

public record CsvExport(string FileName, byte[] Content);
