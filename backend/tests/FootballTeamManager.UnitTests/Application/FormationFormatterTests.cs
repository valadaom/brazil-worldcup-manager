using FootballTeamManager.Application.Teams;

namespace FootballTeamManager.UnitTests.Application;

public class FormationFormatterTests
{
    [Theory]
    [InlineData("4-4-2", "442")]
    [InlineData("4-3-3", "433")]
    [InlineData("3-4-3", "343")]
    [InlineData("5-4-1", "541")]
    public void ToCompact_ReturnsExpectedCompactFormation(string formation, string expected)
    {
        var compact = FormationFormatter.ToCompact(formation);

        Assert.Equal(expected, compact);
    }
}
