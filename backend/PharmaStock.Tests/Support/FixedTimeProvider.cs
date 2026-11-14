namespace PharmaStock.Tests.Support;

/// <summary>Freezes "now" so expiration rules can be tested with exact dates.</summary>
public sealed class FixedTimeProvider : TimeProvider
{
    public static readonly DateOnly Today = new(2026, 6, 15);

    private readonly DateTimeOffset _now = new(2026, 6, 15, 10, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => _now;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
