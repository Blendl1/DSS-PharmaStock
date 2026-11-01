namespace PharmaStock.Application.Common;

public static class TimeProviderExtensions
{
    /// <summary>The pharmacy's local calendar date, used for all expiration checks.</summary>
    public static DateOnly Today(this TimeProvider time) =>
        DateOnly.FromDateTime(time.GetLocalNow().DateTime);

    public static DateTime UtcNow(this TimeProvider time) => time.GetUtcNow().UtcDateTime;
}
