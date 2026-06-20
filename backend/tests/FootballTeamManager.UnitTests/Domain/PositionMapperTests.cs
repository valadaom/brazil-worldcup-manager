using FootballTeamManager.Domain.Players;

namespace FootballTeamManager.UnitTests.Domain;

public class PositionMapperTests
{
    [Theory]
    [InlineData(50, 90, PlayerPosition.Goalkeeper)]
    [InlineData(50, 75, PlayerPosition.CenterBack)]
    [InlineData(10, 75, PlayerPosition.LeftBack)]
    [InlineData(90, 75, PlayerPosition.RightBack)]
    [InlineData(50, 55, PlayerPosition.DefensiveMidfielder)]
    [InlineData(10, 50, PlayerPosition.LeftMidfielder)]
    [InlineData(90, 50, PlayerPosition.RightMidfielder)]
    [InlineData(50, 30, PlayerPosition.AttackingMidfielder)]
    [InlineData(50, 10, PlayerPosition.Forward)]
    public void FromCoordinates_ReturnsExpectedPosition(decimal xCoordinate, decimal yCoordinate, PlayerPosition expected)
    {
        var position = PositionMapper.FromCoordinates(xCoordinate, yCoordinate);

        Assert.Equal(expected, position);
    }

    [Theory]
    [InlineData(-1, 50)]
    [InlineData(50, 101)]
    public void FromCoordinates_ThrowsArgumentOutOfRangeException_WhenCoordinatesAreOutsidePitch(decimal xCoordinate, decimal yCoordinate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PositionMapper.FromCoordinates(xCoordinate, yCoordinate));
    }
}
