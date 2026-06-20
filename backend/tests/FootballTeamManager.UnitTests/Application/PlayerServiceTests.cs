using FootballTeamManager.Application.Players;
using FootballTeamManager.Domain.Players;
using FootballTeamManager.UnitTests.Support.Fakes;

namespace FootballTeamManager.UnitTests.Application;

public class PlayerServiceTests
{
    [Fact]
    public async Task CreateAsync_ThrowsInvalidOperationException_WhenTeamAlreadyHasElevenPlayers()
    {
        var repository = new InMemoryPlayerRepository();
        for (var index = 1; index <= TeamRules.MaximumPlayers; index++)
        {
            await repository.AddAsync(Player.Create(Guid.NewGuid(), $"Player {index}", 25, 50, 10), CancellationToken.None);
        }

        var service = new PlayerService(repository);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreatePlayerRequest("Extra Player", 22, 50, 10), CancellationToken.None));

        Assert.Contains("11 players", exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_RecalculatesPosition_WhenCoordinatesChange()
    {
        var repository = new InMemoryPlayerRepository();
        var player = Player.Create(Guid.NewGuid(), "Striker", 25, 50, 10);
        await repository.AddAsync(player, CancellationToken.None);
        var service = new PlayerService(repository);

        var updated = await service.UpdateAsync(
            player.Id,
            new UpdatePlayerRequest("New Goalkeeper", 26, 50, 90),
            CancellationToken.None);

        Assert.Equal(PlayerPosition.Goalkeeper, updated.Position);
    }
}
