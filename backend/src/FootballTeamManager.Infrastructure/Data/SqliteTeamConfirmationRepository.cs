using System.Text.Json;
using FootballTeamManager.Application.Teams;
using Microsoft.Data.Sqlite;

namespace FootballTeamManager.Infrastructure.Data;

public sealed class SqliteTeamConfirmationRepository : ITeamConfirmationRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly SqliteConnectionFactory _connectionFactory;

    public SqliteTeamConfirmationRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task SaveAsync(ConfirmedLineup confirmation, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO TeamConfirmations (Id, Formation, PlayersJson, ConfirmedAt)
            VALUES ($id, $formation, $playersJson, $confirmedAt);
            """;
        command.Parameters.AddWithValue("$id", confirmation.Id.ToString());
        command.Parameters.AddWithValue("$formation", confirmation.Formation);
        command.Parameters.AddWithValue("$playersJson", JsonSerializer.Serialize(confirmation.Players, JsonOptions));
        command.Parameters.AddWithValue("$confirmedAt", confirmation.ConfirmedAt.ToString("O"));

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<ConfirmedLineup?> GetLatestAsync(CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Formation, PlayersJson, ConfirmedAt
            FROM TeamConfirmations
            ORDER BY ConfirmedAt DESC
            LIMIT 1;
            """;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var players = JsonSerializer.Deserialize<ConfirmedLineupPlayer[]>(reader.GetString(2), JsonOptions)
            ?? [];

        return new ConfirmedLineup(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            players,
            DateTimeOffset.Parse(reader.GetString(3)));
    }
}
