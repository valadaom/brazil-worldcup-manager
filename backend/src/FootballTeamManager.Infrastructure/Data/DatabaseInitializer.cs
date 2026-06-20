using FootballTeamManager.Application.Auth;
using FootballTeamManager.Domain.Players;
using Microsoft.Data.Sqlite;

namespace FootballTeamManager.Infrastructure.Data;

public sealed class DatabaseInitializer
{
    private readonly SqliteConnectionFactory _connectionFactory;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseInitializer(SqliteConnectionFactory connectionFactory, IPasswordHasher passwordHasher)
    {
        _connectionFactory = connectionFactory;
        _passwordHasher = passwordHasher;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await ExecuteAsync(connection, """
            CREATE TABLE IF NOT EXISTS Users (
                Id TEXT PRIMARY KEY,
                Email TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                DisplayName TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );
            """, cancellationToken);

        await ExecuteAsync(connection, """
            CREATE TABLE IF NOT EXISTS Players (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL,
                Age INTEGER NOT NULL,
                XCoordinate REAL NOT NULL,
                YCoordinate REAL NOT NULL,
                Position TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            );
            """, cancellationToken);

        await ExecuteAsync(connection, """
            CREATE TABLE IF NOT EXISTS TeamConfirmations (
                Id TEXT PRIMARY KEY,
                Formation TEXT NOT NULL,
                PlayersJson TEXT NOT NULL,
                ConfirmedAt TEXT NOT NULL
            );
            """, cancellationToken);

        await SeedDemoUserAsync(connection, cancellationToken);
        await SeedPlayersAsync(connection, cancellationToken);
    }

    private async Task SeedDemoUserAsync(SqliteConnection connection, CancellationToken cancellationToken)
    {
        var count = await CountAsync(connection, "Users", cancellationToken);
        if (count > 0)
        {
            return;
        }

        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Users (Id, Email, PasswordHash, DisplayName, CreatedAt)
            VALUES ($id, $email, $passwordHash, $displayName, $createdAt);
            """;
        command.Parameters.AddWithValue("$id", Guid.Parse("11111111-1111-1111-1111-111111111111").ToString());
        command.Parameters.AddWithValue("$email", "coach@brazil.test");
        command.Parameters.AddWithValue("$passwordHash", _passwordHasher.Hash("Demo123!"));
        command.Parameters.AddWithValue("$displayName", "Brazil Coach");
        command.Parameters.AddWithValue("$createdAt", DateTimeOffset.UtcNow.ToString("O"));

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task SeedPlayersAsync(SqliteConnection connection, CancellationToken cancellationToken)
    {
        var count = await CountAsync(connection, "Players", cancellationToken);
        if (count > 0)
        {
            return;
        }

        var players = new[]
        {
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222201"), "Alisson Becker", 31, 50, 90),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222202"), "Guilherme Arana", 27, 10, 75),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222203"), "Marquinhos", 30, 45, 75),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222204"), "Gabriel Magalhaes", 26, 55, 75),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222205"), "Danilo", 32, 90, 75),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222206"), "Bruno Guimaraes", 26, 50, 55),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222207"), "Lucas Paqueta", 26, 50, 30),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222208"), "Vinicius Junior", 23, 10, 50),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222209"), "Rodrygo", 23, 90, 50),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222210"), "Endrick", 18, 45, 10),
            Player.Create(Guid.Parse("22222222-2222-2222-2222-222222222211"), "Richarlison", 27, 55, 10)
        };

        foreach (var player in players)
        {
            var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Players (Id, Name, Age, XCoordinate, YCoordinate, Position, CreatedAt, UpdatedAt)
                VALUES ($id, $name, $age, $xCoordinate, $yCoordinate, $position, $createdAt, $updatedAt);
                """;
            command.Parameters.AddWithValue("$id", player.Id.ToString());
            command.Parameters.AddWithValue("$name", player.Name);
            command.Parameters.AddWithValue("$age", player.Age);
            command.Parameters.AddWithValue("$xCoordinate", player.XCoordinate);
            command.Parameters.AddWithValue("$yCoordinate", player.YCoordinate);
            command.Parameters.AddWithValue("$position", player.Position.ToString());
            command.Parameters.AddWithValue("$createdAt", player.CreatedAt.ToString("O"));
            command.Parameters.AddWithValue("$updatedAt", player.UpdatedAt.ToString("O"));

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task<long> CountAsync(SqliteConnection connection, string tableName, CancellationToken cancellationToken)
    {
        var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM {tableName};";
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return (long)(result ?? 0L);
    }

    private static async Task ExecuteAsync(SqliteConnection connection, string sql, CancellationToken cancellationToken)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
