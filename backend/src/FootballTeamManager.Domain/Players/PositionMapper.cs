namespace FootballTeamManager.Domain.Players;

public static class PositionMapper
{
    public static PlayerPosition FromCoordinates(decimal xCoordinate, decimal yCoordinate)
    {
        EnsureCoordinate(nameof(xCoordinate), xCoordinate);
        EnsureCoordinate(nameof(yCoordinate), yCoordinate);

        if (yCoordinate >= 85 && xCoordinate is >= 35 and <= 65)
        {
            return PlayerPosition.Goalkeeper;
        }

        if (yCoordinate >= 65)
        {
            if (xCoordinate < 25)
            {
                return PlayerPosition.LeftBack;
            }

            if (xCoordinate > 75)
            {
                return PlayerPosition.RightBack;
            }

            return PlayerPosition.CenterBack;
        }

        if (yCoordinate >= 40)
        {
            if (xCoordinate < 25)
            {
                return PlayerPosition.LeftMidfielder;
            }

            if (xCoordinate > 75)
            {
                return PlayerPosition.RightMidfielder;
            }

            return PlayerPosition.DefensiveMidfielder;
        }

        return yCoordinate >= 25 ? PlayerPosition.AttackingMidfielder : PlayerPosition.Forward;
    }

    private static void EnsureCoordinate(string name, decimal value)
    {
        if (value is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(name, "Pitch coordinates must be between 0 and 100.");
        }
    }
}
