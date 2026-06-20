using System.Net.Http.Json;
using FootballTeamManager.Application.Auth;

namespace FootballTeamManager.ApiTests.Support;

internal static class ApiAuthHelper
{
    internal static async Task<AuthResponse> LoginAsDemoCoachAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("coach@brazil.test", "Demo123!"));
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AuthResponse>()
            ?? throw new InvalidOperationException("Login response was empty.");
    }
}
