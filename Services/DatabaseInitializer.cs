using Microsoft.Data.Sqlite;

namespace Mystina.Services;

public static class DatabaseInitializer
{
    public static void Initialize(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MessageBoardConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:MessageBoardConnection is required.");
        }

        var connectionOptions = new SqliteConnectionStringBuilder(connectionString);
        if (!string.IsNullOrWhiteSpace(connectionOptions.DataSource) &&
            connectionOptions.DataSource != ":memory:")
        {
            var databasePath = Path.GetFullPath(connectionOptions.DataSource);
            var databaseDirectory = Path.GetDirectoryName(databasePath);
            if (databaseDirectory is not null)
            {
                Directory.CreateDirectory(databaseDirectory);
            }
        }

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Messages (
                Username TEXT NOT NULL,
                Topic TEXT,
                Content TEXT NOT NULL,
                IPAddress TEXT NOT NULL,
                DateTime TEXT NOT NULL,
                ReplyGuid TEXT,
                Guid TEXT NOT NULL PRIMARY KEY
            );
            """;
        command.ExecuteNonQuery();
    }
}
