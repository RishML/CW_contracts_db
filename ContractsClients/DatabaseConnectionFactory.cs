using Npgsql;

namespace ContractsClients;

public static class DatabaseConnectionFactory
{
    private static readonly string[] DefaultConnectionStrings =
    [
        "Host=localhost;Port=5433;Database=Maksimova_CW_contracts;Username=postgres;Password=postgres"
    ];

    public static NpgsqlConnection CreateOpenConnection()
    {
        List<Exception> errors = [];

        foreach (string connectionString in GetCandidateConnectionStrings())
        {
            try
            {
                NpgsqlConnection connection = new(connectionString);
                connection.Open();
                return connection;
            }
            catch (Exception exception)
            {
                errors.Add(exception);
            }
        }

        throw new InvalidOperationException(
            "Не удалось подключиться к PostgreSQL. Если БД запущена внутри VirtualBox в режиме NAT, " +
            "для доступа с Windows-хоста обычно нужен проброс порта 5432 или сетевой адаптер в режиме Bridged.",
            new AggregateException(errors));
    }

    private static IEnumerable<string> GetCandidateConnectionStrings()
    {
        string? overrideConnection = Environment.GetEnvironmentVariable("CONTRACTS_DB_CONNECTION");
        if (!string.IsNullOrWhiteSpace(overrideConnection))
        {
            yield return overrideConnection;
        }

        foreach (string connectionString in DefaultConnectionStrings)
        {
            yield return connectionString;
        }
    }

    public static int GetInt32(NpgsqlDataReader reader, string columnName)
    {
        return reader.GetInt32(reader.GetOrdinal(columnName));
    }

    public static string GetString(NpgsqlDataReader reader, string columnName)
    {
        int ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }

    public static decimal GetDecimal(NpgsqlDataReader reader, string columnName)
    {
        int ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? 0m : reader.GetDecimal(ordinal);
    }

    public static DateTime GetDateTime(NpgsqlDataReader reader, string columnName)
    {
        return reader.GetDateTime(reader.GetOrdinal(columnName));
    }

    public static DateTime? GetNullableDateTime(NpgsqlDataReader reader, string columnName)
    {
        int ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
    }
}
