namespace PharmaStock.Infrastructure.Identity;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "PharmaStock";
    public string Audience { get; set; } = "PharmaStock.Client";

    /// <summary>Signing key, at least 32 characters. Never commit a production key.</summary>
    public string Key { get; set; } = string.Empty;

    public int ExpiresMinutes { get; set; } = 480;
}
