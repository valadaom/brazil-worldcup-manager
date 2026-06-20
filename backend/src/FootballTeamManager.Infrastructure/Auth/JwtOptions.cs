namespace FootballTeamManager.Infrastructure.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "FootballTeamManager";
    public string Audience { get; init; } = "FootballTeamManager";
    public string SigningKey { get; init; } = "development-signing-key-change-me-32";
    public int ExpirationMinutes { get; init; } = 120;
}
