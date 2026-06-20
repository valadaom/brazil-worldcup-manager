using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FootballTeamManager.ApiTests.Support;
using FootballTeamManager.Application.Auth;

namespace FootballTeamManager.ApiTests.Auth;

public class AuthEndpointsTests
{
    [Fact]
    public async Task GetAuthPublic_Returns404NotFound_WhenEndpointIsRemoved()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/auth/public");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostRegister_ReturnsCreatedWithToken_WhenRequestIsValid()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var email = $"coach-{Guid.NewGuid():N}@brazil.test";

        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterUserRequest(email, "Demo123!", "New Coach"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>()
            ?? throw new InvalidOperationException("Register response was empty.");

        Assert.Equal(email, auth.Email);
        Assert.False(string.IsNullOrWhiteSpace(auth.Token));
    }

    [Fact]
    public async Task GetAuthMe_Returns401Unauthorized_WhenTokenIsMissing()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAuthMe_ReturnsUserProfile_WhenTokenIsValid()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var auth = await ApiAuthHelper.LoginAsDemoCoachAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var profile = await client.GetFromJsonAsync<UserResponse>("/api/auth/me", ApiTestJson.Options);

        Assert.NotNull(profile);
        Assert.Equal(auth.Id, profile.Id);
        Assert.Equal(auth.Email, profile.Email);
        Assert.Equal(auth.DisplayName, profile.DisplayName);
    }
}
