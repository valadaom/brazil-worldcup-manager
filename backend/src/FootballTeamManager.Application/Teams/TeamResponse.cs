using FootballTeamManager.Application.Players;

namespace FootballTeamManager.Application.Teams;

public sealed record TeamResponse(string Name, string Formation, IReadOnlyCollection<PlayerResponse> Players);
