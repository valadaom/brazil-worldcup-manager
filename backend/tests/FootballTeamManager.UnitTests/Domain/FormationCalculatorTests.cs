using FootballTeamManager.Domain.Players;
using FootballTeamManager.Domain.Teams;

namespace FootballTeamManager.UnitTests.Domain;

public class FormationCalculatorTests
{
    [Fact]
    public void Calculate_ReturnsExpectedFormation_WhenFullLineupIsProvided()
    {
        var players = new[]
        {
            Player.Create(Guid.NewGuid(), "Goalkeeper", 31, 50, 90),
            Player.Create(Guid.NewGuid(), "Left Back", 26, 10, 75),
            Player.Create(Guid.NewGuid(), "Center Back One", 29, 45, 75),
            Player.Create(Guid.NewGuid(), "Center Back Two", 28, 55, 75),
            Player.Create(Guid.NewGuid(), "Right Back", 25, 90, 75),
            Player.Create(Guid.NewGuid(), "Left Midfielder", 24, 10, 50),
            Player.Create(Guid.NewGuid(), "Defensive Midfielder", 30, 50, 55),
            Player.Create(Guid.NewGuid(), "Attacking Midfielder", 27, 50, 30),
            Player.Create(Guid.NewGuid(), "Right Midfielder", 23, 90, 50),
            Player.Create(Guid.NewGuid(), "Forward One", 28, 45, 10),
            Player.Create(Guid.NewGuid(), "Forward Two", 29, 55, 10)
        };

        var formation = FormationCalculator.Calculate(players);

        Assert.Equal("4-4-2", formation);
    }
}
