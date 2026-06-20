using FootballTeamManager.Application.Teams;
using FootballTeamManager.Domain.Players;
using FootballTeamManager.UnitTests.Support.Fakes;
using FootballTeamManager.UnitTests.Support.Fixtures;

namespace FootballTeamManager.UnitTests.Application;

public class TeamServiceTests
{
    [Fact]
    public async Task ConfirmTeamAsync_ThrowsInvalidOperationException_WhenLineupDoesNotHaveElevenPlayers()
    {
        var playerRepository = new InMemoryPlayerRepository();
        var confirmationRepository = new InMemoryTeamConfirmationRepository();
        await playerRepository.AddAsync(Player.Create(Guid.NewGuid(), "Player One", 25, 50, 90), CancellationToken.None);

        var service = new TeamService(playerRepository, confirmationRepository);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ConfirmTeamAsync(CancellationToken.None));

        Assert.Contains("exactly 11 players", exception.Message);
    }

    [Fact]
    public async Task GetPublicConfirmedLineupAsync_ReturnsNull_WhenNoConfirmationExists()
    {
        var service = new TeamService(new InMemoryPlayerRepository(), new InMemoryTeamConfirmationRepository());

        var publicLineup = await service.GetPublicConfirmedLineupAsync(CancellationToken.None);

        Assert.Null(publicLineup);
    }

    [Fact]
    public async Task ConfirmTeamAsync_StoresNameAndPositionOnly_WhenLineupIsComplete()
    {
        var playerRepository = new InMemoryPlayerRepository();
        var confirmationRepository = new InMemoryTeamConfirmationRepository();
        await TeamLineupSeed.SeedFullLineupAsync(playerRepository);

        var service = new TeamService(playerRepository, confirmationRepository);
        var confirmation = await service.ConfirmTeamAsync(CancellationToken.None);

        Assert.Equal(11, confirmation.Players.Count);
        Assert.Contains(confirmation.Players, player => player.Name == "Goalkeeper" && player.Position == "Goalkeeper");
        Assert.All(confirmation.Players, player =>
        {
            Assert.False(string.IsNullOrWhiteSpace(player.Name));
            Assert.False(string.IsNullOrWhiteSpace(player.Position));
        });
    }

    [Fact]
    public async Task ConfirmTeamAsync_ReturnsLatestConfirmation_WhenLineupIsConfirmedAgain()
    {
        var playerRepository = new InMemoryPlayerRepository();
        var confirmationRepository = new InMemoryTeamConfirmationRepository();
        await TeamLineupSeed.SeedFullLineupAsync(playerRepository);

        var service = new TeamService(playerRepository, confirmationRepository);
        await service.ConfirmTeamAsync(CancellationToken.None);

        var midfielder = (await playerRepository.GetAllAsync(CancellationToken.None))
            .Single(player => player.Name == "Defensive Midfielder");
        await playerRepository.UpdateAsync(
            midfielder.Update("Defensive Midfielder", midfielder.Age, 50, 10),
            CancellationToken.None);

        var latestConfirmation = await service.ConfirmTeamAsync(CancellationToken.None);
        var publicLineup = await service.GetPublicConfirmedLineupAsync(CancellationToken.None);

        Assert.NotNull(publicLineup);
        Assert.Equal(latestConfirmation.Formation, publicLineup.Formation);
        Assert.Contains(publicLineup.Players, player => player.Position == "Forward");
    }

    [Fact]
    public async Task GetPublicConfirmedLineupAsync_ReturnsLatestConfirmedLineup_WhenLineupIsConfirmed()
    {
        var playerRepository = new InMemoryPlayerRepository();
        var confirmationRepository = new InMemoryTeamConfirmationRepository();
        await TeamLineupSeed.SeedFullLineupAsync(playerRepository);

        var service = new TeamService(playerRepository, confirmationRepository);

        var confirmation = await service.ConfirmTeamAsync(CancellationToken.None);
        var publicLineup = await service.GetPublicConfirmedLineupAsync(CancellationToken.None);

        Assert.Equal("442", confirmation.Formation);
        Assert.NotNull(publicLineup);
        Assert.Equal(confirmation.Formation, publicLineup.Formation);
        Assert.Equal(11, publicLineup.Players.Count);
        Assert.DoesNotContain("-", publicLineup.Formation);
        Assert.All(publicLineup.Players, player => Assert.False(string.IsNullOrWhiteSpace(player.Name)));
    }
}
