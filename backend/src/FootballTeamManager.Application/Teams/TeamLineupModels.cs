namespace FootballTeamManager.Application.Teams;

public sealed record ConfirmedLineupPlayer(string Name, string Position);

public sealed record ConfirmedLineup(
    Guid Id,
    string Formation,
    IReadOnlyCollection<ConfirmedLineupPlayer> Players,
    DateTimeOffset ConfirmedAt);

public sealed record PublicTeamLineupResponse(
    string Formation,
    IReadOnlyCollection<ConfirmedLineupPlayer> Players);

public sealed record TeamConfirmationResponse(
    string Formation,
    IReadOnlyCollection<ConfirmedLineupPlayer> Players,
    DateTimeOffset ConfirmedAt);
