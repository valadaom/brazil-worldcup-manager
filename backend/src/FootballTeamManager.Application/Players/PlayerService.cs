using FootballTeamManager.Domain.Players;

namespace FootballTeamManager.Application.Players;

public sealed class PlayerService
{
    private readonly IPlayerRepository _playerRepository;

    public PlayerService(IPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public async Task<IReadOnlyCollection<PlayerResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var players = await _playerRepository.GetAllAsync(cancellationToken);
        return players.Select(PlayerResponse.FromPlayer).ToArray();
    }

    public async Task<PlayerResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var player = await _playerRepository.GetByIdAsync(id, cancellationToken);
        return player is null ? null : PlayerResponse.FromPlayer(player);
    }

    public async Task<PlayerResponse> CreateAsync(CreatePlayerRequest request, CancellationToken cancellationToken)
    {
        var currentPlayers = await _playerRepository.GetAllAsync(cancellationToken);
        if (currentPlayers.Count >= TeamRules.MaximumPlayers)
        {
            throw new InvalidOperationException("Brazil's starting eleven cannot contain more than 11 players.");
        }

        var player = Player.Create(Guid.NewGuid(), request.Name, request.Age, request.XCoordinate, request.YCoordinate);
        await _playerRepository.AddAsync(player, cancellationToken);

        return PlayerResponse.FromPlayer(player);
    }

    public async Task<PlayerResponse> UpdateAsync(Guid id, UpdatePlayerRequest request, CancellationToken cancellationToken)
    {
        var player = await _playerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Player was not found.");

        var updated = player.Update(request.Name, request.Age, request.XCoordinate, request.YCoordinate);
        await _playerRepository.UpdateAsync(updated, cancellationToken);

        return PlayerResponse.FromPlayer(updated);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var player = await _playerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Player was not found.");

        await _playerRepository.DeleteAsync(player.Id, cancellationToken);
    }
}
