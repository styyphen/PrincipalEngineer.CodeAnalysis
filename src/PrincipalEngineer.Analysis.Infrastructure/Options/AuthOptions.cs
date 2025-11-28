namespace PrincipalEngineer.Analysis.Infrastructure.Options;

public class AuthOptions
{
    public const string SectionName = "Auth";
    public string JwtIssuer { get; set; } = string.Empty;
    public string JwtAudience { get; set; } = string.Empty;
    public string JwtSigningKey { get; set; } = string.Empty; // store in secret/KeyVault in real envs
    public string ApiKeyHeader { get; set; } = "X-API-KEY";
}
