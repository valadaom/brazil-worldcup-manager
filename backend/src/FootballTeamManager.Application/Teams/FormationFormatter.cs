namespace FootballTeamManager.Application.Teams;

public static class FormationFormatter
{
    public static string ToCompact(string formation)
    {
        return formation.Replace("-", string.Empty, StringComparison.Ordinal);
    }
}
