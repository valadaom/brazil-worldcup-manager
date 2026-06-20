using FootballTeamManager.Application.Players;
using FootballTeamManager.Domain.Players;
using FootballTeamManager.Domain.Teams;

namespace FootballTeamManager.Application.Teams;

public sealed class TeamService
{
    private readonly IPlayerRepository _playerRepository;
    private readonly ITeamConfirmationRepository _teamConfirmationRepository;

    public TeamService(IPlayerRepository playerRepository, ITeamConfirmationRepository teamConfirmationRepository)
    {
        _playerRepository = playerRepository;
        _teamConfirmationRepository = teamConfirmationRepository;
    }

    public async Task<TeamResponse> GetTeamAsync(CancellationToken cancellationToken)
    {
        var players = await _playerRepository.GetAllAsync(cancellationToken);
        var formation = FormationCalculator.Calculate(players);

        return new TeamResponse(
            TeamRules.DefaultTeamName,
            formation,
            players.Select(PlayerResponse.FromPlayer).ToArray());
    }

    public async Task<TeamConfirmationResponse> ConfirmTeamAsync(CancellationToken cancellationToken)
    {
        var players = await _playerRepository.GetAllAsync(cancellationToken);
        if (players.Count != TeamRules.MaximumPlayers)
        {
            throw new InvalidOperationException("Brazil's starting eleven must contain exactly 11 players before confirmation.");
        }

        var formation = FormationFormatter.ToCompact(FormationCalculator.Calculate(players));
        var confirmedAt = DateTimeOffset.UtcNow;
        var lineupPlayers = players
            .Select(player => new ConfirmedLineupPlayer(player.Name, player.Position.ToString()))
            .ToArray();

        var confirmation = new ConfirmedLineup(Guid.NewGuid(), formation, lineupPlayers, confirmedAt);
        await _teamConfirmationRepository.SaveAsync(confirmation, cancellationToken);

        return new TeamConfirmationResponse(formation, lineupPlayers, confirmedAt);
    }

    public async Task<PublicTeamLineupResponse?> GetPublicConfirmedLineupAsync(CancellationToken cancellationToken)
    {
        var confirmation = await _teamConfirmationRepository.GetLatestAsync(cancellationToken);
        return confirmation is null
            ? null
            : new PublicTeamLineupResponse(confirmation.Formation, confirmation.Players);
    }
}
