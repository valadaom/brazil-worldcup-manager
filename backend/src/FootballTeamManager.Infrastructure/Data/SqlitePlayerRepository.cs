using FootballTeamManager.Application.Players;
using FootballTeamManager.Domain.Players;
using Microsoft.Data.Sqlite;

namespace FootballTeamManager.Infrastructure.Data;

public sealed class SqlitePlayerRepository : IPlayerRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqlitePlayerRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Age, XCoordinate, YCoordinate, Position, CreatedAt, UpdatedAt
            FROM Players
            ORDER BY CreatedAt;
            """;

        var players = new List<Player>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            players.Add(ReadPlayer(reader));
        }

        return players;
    }

    public async Task<Player?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Age, XCoordinate, YCoordinate, Position, CreatedAt, UpdatedAt
            FROM Players
            WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", id.ToString());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadPlayer(reader) : null;
    }

    public async Task AddAsync(Player player, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Players (Id, Name, Age, XCoordinate, YCoordinate, Position, CreatedAt, UpdatedAt)
            VALUES ($id, $name, $age, $xCoordinate, $yCoordinate, $position, $createdAt, $updatedAt);
            """;
        AddPlayerParameters(command, player);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(Player player, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Players
            SET Name = $name,
                Age = $age,
                XCoordinate = $xCoordinate,
                YCoordinate = $yCoordinate,
                Position = $position,
                UpdatedAt = $updatedAt
            WHERE Id = $id;
            """;
        AddPlayerParameters(command, player);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Players WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static Player ReadPlayer(SqliteDataReader reader)
    {
        return Player.CreateExisting(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            reader.GetInt32(2),
            reader.GetDecimal(3),
            reader.GetDecimal(4),
            Enum.Parse<PlayerPosition>(reader.GetString(5)),
            DateTimeOffset.Parse(reader.GetString(6)),
            DateTimeOffset.Parse(reader.GetString(7)));
    }

    private static void AddPlayerParameters(SqliteCommand command, Player player)
    {
        command.Parameters.AddWithValue("$id", player.Id.ToString());
        command.Parameters.AddWithValue("$name", player.Name);
        command.Parameters.AddWithValue("$age", player.Age);
        command.Parameters.AddWithValue("$xCoordinate", player.XCoordinate);
        command.Parameters.AddWithValue("$yCoordinate", player.YCoordinate);
        command.Parameters.AddWithValue("$position", player.Position.ToString());
        command.Parameters.AddWithValue("$createdAt", player.CreatedAt.ToString("O"));
        command.Parameters.AddWithValue("$updatedAt", player.UpdatedAt.ToString("O"));
    }
}
