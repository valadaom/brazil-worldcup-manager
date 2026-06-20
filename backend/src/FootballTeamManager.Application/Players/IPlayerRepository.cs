using FootballTeamManager.Domain.Players;

namespace FootballTeamManager.Application.Players;

public interface IPlayerRepository
{
    Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken);
    Task<Player?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Player player, CancellationToken cancellationToken);
    Task UpdateAsync(Player player, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
