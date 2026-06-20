using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace FootballTeamManager.ApiTests.Support;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"football-team-manager-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        var connectionString = $"Data Source={_databasePath}";

        builder.UseSetting("ConnectionStrings:Default", connectionString);
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = connectionString,
                ["Jwt:SigningKey"] = "football-team-manager-development-signing-key",
                ["Jwt:Issuer"] = "FootballTeamManager",
                ["Jwt:Audience"] = "FootballTeamManager"
            });
        });
    }
}
