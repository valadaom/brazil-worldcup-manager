using FootballTeamManager.Application.Players;
using FootballTeamManager.Domain.Players;

namespace FootballTeamManager.UnitTests.Support.Fakes;

internal sealed class InMemoryPlayerRepository : IPlayerRepository
{
    private readonly List<Player> _players = [];

    public Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyCollection<Player>>(_players.ToArray());
    }

    public Task<Player?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_players.SingleOrDefault(player => player.Id == id));
    }

    public Task AddAsync(Player player, CancellationToken cancellationToken)
    {
        _players.Add(player);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Player player, CancellationToken cancellationToken)
    {
        var index = _players.FindIndex(existing => existing.Id == player.Id);
        _players[index] = player;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        _players.RemoveAll(player => player.Id == id);
        return Task.CompletedTask;
    }
}
