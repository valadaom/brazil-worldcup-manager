using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FootballTeamManager.ApiTests.Support;
using FootballTeamManager.Application.Players;
using FootballTeamManager.Application.Teams;

namespace FootballTeamManager.ApiTests.Team;

public class TeamConfirmationTests
{
    [Fact]
    public async Task GetTeamPublic_Returns404NotFound_WhenNoLineupWasConfirmed()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/team/public");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostTeamConfirm_Returns409Conflict_WhenLineupIsIncomplete()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var auth = await ApiAuthHelper.LoginAsDemoCoachAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var players = await client.GetFromJsonAsync<PlayerResponse[]>("/api/players", ApiTestJson.Options);
        Assert.NotNull(players);

        var playerToDelete = players[0];
        var deleteResponse = await client.DeleteAsync($"/api/players/{playerToDelete.Id}");
        deleteResponse.EnsureSuccessStatusCode();

        var confirmResponse = await client.PostAsync("/api/team/confirm", null);

        Assert.Equal(HttpStatusCode.Conflict, confirmResponse.StatusCode);
    }

    [Fact]
    public async Task GetTeamPublic_ReturnsUpdatedLineup_WhenLineupIsConfirmedAgain()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var auth = await ApiAuthHelper.LoginAsDemoCoachAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var firstConfirm = await client.PostAsync("/api/team/confirm", null);
        firstConfirm.EnsureSuccessStatusCode();

        var players = await client.GetFromJsonAsync<PlayerResponse[]>("/api/players", ApiTestJson.Options);
        Assert.NotNull(players);

        var midfielder = players.Single(player => player.Name == "Bruno Guimaraes");
        var updateResponse = await client.PutAsJsonAsync(
            $"/api/players/{midfielder.Id}",
            new
            {
                name = midfielder.Name,
                age = midfielder.Age,
                xCoordinate = 50m,
                yCoordinate = 10m
            },
            ApiTestJson.Options);
        updateResponse.EnsureSuccessStatusCode();

        var secondConfirm = await client.PostAsync("/api/team/confirm", null);
        secondConfirm.EnsureSuccessStatusCode();

        client.DefaultRequestHeaders.Authorization = null;

        var publicLineup = await client.GetFromJsonAsync<PublicTeamLineupResponse>("/api/team/public", ApiTestJson.Options);

        Assert.NotNull(publicLineup);
        Assert.Contains(publicLineup.Players, player => player.Name == "Bruno Guimaraes" && player.Position == "Forward");
    }

    [Fact]
    public async Task GetTeamPublic_ReturnsConfirmedLineup_WhenLineupWasConfirmed()
    {
        using var factory = new ApiFactory();
        var client = factory.CreateClient();
        var auth = await ApiAuthHelper.LoginAsDemoCoachAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var confirmResponse = await client.PostAsync("/api/team/confirm", null);
        confirmResponse.EnsureSuccessStatusCode();

        client.DefaultRequestHeaders.Authorization = null;

        var publicLineup = await client.GetFromJsonAsync<PublicTeamLineupResponse>("/api/team/public", ApiTestJson.Options);

        Assert.NotNull(publicLineup);
        Assert.Equal(11, publicLineup.Players.Count);
        Assert.DoesNotContain("-", publicLineup.Formation);
        Assert.All(publicLineup.Players, player =>
        {
            Assert.False(string.IsNullOrWhiteSpace(player.Name));
            Assert.False(string.IsNullOrWhiteSpace(player.Position));
        });
    }
}
