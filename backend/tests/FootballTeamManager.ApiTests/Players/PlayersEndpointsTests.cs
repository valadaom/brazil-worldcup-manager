using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FootballTeamManager.ApiTests.Support;
using FootballTeamManager.Application.Players;

namespace FootballTeamManager.ApiTests.Players;

public class PlayersEndpointsTests
{
    [Fact]
    public async Task GetPlayers_Returns401Unauthorized_WhenTokenIsMissing()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/players");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetPlayers_ReturnsSeededLineup_WhenAuthenticatedAsDemoCoach()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var auth = await ApiAuthHelper.LoginAsDemoCoachAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var players = await client.GetFromJsonAsync<PlayerResponse[]>("/api/players", ApiTestJson.Options);

        Assert.NotNull(players);
        Assert.Equal(11, players.Length);
    }
}
