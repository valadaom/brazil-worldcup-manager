namespace FootballTeamManager.Application.Players;

public sealed record CreatePlayerRequest(string Name, int Age, decimal XCoordinate, decimal YCoordinate);

public sealed record UpdatePlayerRequest(string Name, int Age, decimal XCoordinate, decimal YCoordinate);
