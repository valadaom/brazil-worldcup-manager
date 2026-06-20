namespace FootballTeamManager.Application.Teams;

public interface ITeamConfirmationRepository
{
    Task SaveAsync(ConfirmedLineup confirmation, CancellationToken cancellationToken);
    Task<ConfirmedLineup?> GetLatestAsync(CancellationToken cancellationToken);
}
