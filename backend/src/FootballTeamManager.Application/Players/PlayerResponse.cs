using FootballTeamManager.Domain.Players;

namespace FootballTeamManager.Application.Players;

public sealed record PlayerResponse(
    Guid Id,
    string Name,
    int Age,
    decimal XCoordinate,
    decimal YCoordinate,
    PlayerPosition Position,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static PlayerResponse FromPlayer(Player player)
    {
        return new PlayerResponse(
            player.Id,
            player.Name,
            player.Age,
            player.XCoordinate,
            player.YCoordinate,
            player.Position,
            player.CreatedAt,
            player.UpdatedAt);
    }
}
