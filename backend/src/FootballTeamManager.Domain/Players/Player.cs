namespace FootballTeamManager.Domain.Players;

public sealed class Player
{
    private Player(
        Guid id,
        string name,
        int age,
        decimal xCoordinate,
        decimal yCoordinate,
        PlayerPosition position,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Id = id;
        Name = name;
        Age = age;
        XCoordinate = xCoordinate;
        YCoordinate = yCoordinate;
        Position = position;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }
    public string Name { get; }
    public int Age { get; }
    public decimal XCoordinate { get; }
    public decimal YCoordinate { get; }
    public PlayerPosition Position { get; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; }

    public static Player Create(Guid id, string name, int age, decimal xCoordinate, decimal yCoordinate)
    {
        var now = DateTimeOffset.UtcNow;
        return CreateExisting(id, name, age, xCoordinate, yCoordinate, PositionMapper.FromCoordinates(xCoordinate, yCoordinate), now, now);
    }

    public static Player CreateExisting(
        Guid id,
        string name,
        int age,
        decimal xCoordinate,
        decimal yCoordinate,
        PlayerPosition position,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Validate(id, name, age, xCoordinate, yCoordinate);
        return new Player(id, name.Trim(), age, xCoordinate, yCoordinate, position, createdAt, updatedAt);
    }

    public Player Update(string name, int age, decimal xCoordinate, decimal yCoordinate)
    {
        return CreateExisting(
            Id,
            name,
            age,
            xCoordinate,
            yCoordinate,
            PositionMapper.FromCoordinates(xCoordinate, yCoordinate),
            CreatedAt,
            DateTimeOffset.UtcNow);
    }

    private static void Validate(Guid id, string name, int age, decimal xCoordinate, decimal yCoordinate)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Player id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Player name is required.", nameof(name));
        }

        if (age is < 16 or > 45)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Player age must be between 16 and 45.");
        }

        _ = PositionMapper.FromCoordinates(xCoordinate, yCoordinate);
    }
}
