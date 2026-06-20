using FootballTeamManager.Domain.Players;

namespace FootballTeamManager.Domain.Teams;

public static class FormationCalculator
{
    public static string Calculate(IEnumerable<Player> players)
    {
        var playerList = players.ToList();

        var defenders = playerList.Count(player =>
            player.Position is PlayerPosition.LeftBack or PlayerPosition.CenterBack or PlayerPosition.RightBack);

        var midfielders = playerList.Count(player =>
            player.Position is PlayerPosition.DefensiveMidfielder
                or PlayerPosition.LeftMidfielder
                or PlayerPosition.RightMidfielder
                or PlayerPosition.AttackingMidfielder);

        var forwards = playerList.Count(player => player.Position == PlayerPosition.Forward);

        return $"{defenders}-{midfielders}-{forwards}";
    }
}
