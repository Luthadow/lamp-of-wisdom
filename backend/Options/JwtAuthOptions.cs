namespace LampOfWisdom.Backend.Options;

public sealed class JwtAuthOptions
{
    public const string SigningKeyVariable = "JWT_SIGNING_KEY";
    public const int MinimumSigningKeyBytes = 32;

    public string Issuer { get; set; } = "lamp-of-wisdom";
    public string Audience { get; set; } = "lamp-of-wisdom-web";
    public string SigningKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 10;
    public int RefreshTokenDays { get; set; } = 30;
}
