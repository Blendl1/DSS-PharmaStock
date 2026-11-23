namespace PharmaStock.Domain.Reports;

/// <summary>
/// A record of a report that a user generated or exported. The report content is not
/// stored, because it is always rebuilt from current data.
/// </summary>
public class GeneratedReport
{
    public int Id { get; set; }
    public ReportType ReportType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Parameters { get; set; }
    public int RowCount { get; set; }
    public string Format { get; set; } = "View";
    public string GeneratedBy { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
}
