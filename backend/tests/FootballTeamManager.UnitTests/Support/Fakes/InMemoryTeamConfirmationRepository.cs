using FootballTeamManager.Application.Teams;

namespace FootballTeamManager.UnitTests.Support.Fakes;

internal sealed class InMemoryTeamConfirmationRepository : ITeamConfirmationRepository
{
    private readonly List<ConfirmedLineup> _confirmations = [];

    public Task SaveAsync(ConfirmedLineup confirmation, CancellationToken cancellationToken)
    {
        _confirmations.Add(confirmation);
        return Task.CompletedTask;
    }

    public Task<ConfirmedLineup?> GetLatestAsync(CancellationToken cancellationToken)
    {
        var latest = _confirmations
            .OrderByDescending(confirmation => confirmation.ConfirmedAt)
            .FirstOrDefault();

        return Task.FromResult(latest);
    }
}
