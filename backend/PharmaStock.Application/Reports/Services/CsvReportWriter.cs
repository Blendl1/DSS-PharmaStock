using System.Globalization;
using System.Text;
using PharmaStock.Application.Reports.Dtos;

namespace PharmaStock.Application.Reports.Services;

public static class CsvReportWriter
{
    public static byte[] Write(ReportResult report)
    {
        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", report.Columns.Select(c => Escape(c.Header))));

        foreach (var row in report.Rows)
        {
            var values = report.Columns.Select(c => Escape(Format(row.GetValueOrDefault(c.Key))));
            csv.AppendLine(string.Join(",", values));
        }

        if (report.Summary.Count > 0)
        {
            csv.AppendLine();
            foreach (var item in report.Summary)
                csv.AppendLine($"{Escape(item.Label)},{Escape(item.Value)}");
        }

        // The byte order mark lets Excel detect UTF-8.
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }

    private static string Format(object? value) => value switch
    {
        null => string.Empty,
        DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime dt => dt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        decimal m => m.ToString("0.00", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty
    };

    private static string Escape(string value)
    {
        if (value.IndexOfAny([',', '"', '\n', '\r']) < 0)
            return value;
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
