namespace EShop.Infrastructure.Security;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";
    public string SecretKey { get; set; } = "e-shop-Super-Secret-Signing-Key-2026-AtLeast32Bytes!";
    public string Issuer { get; set; } = "EShop.Api";
    public string Audience { get; set; } = "EShop.Client";
    public int ExpirationHours { get; set; } = 24;
}
