using Microsoft.Data.Sqlite;

namespace Search.Infrastructure.Persistence;

/// <summary>
/// Creates ADO.NET connections for Dapper. Kept minimal (SQLite-only) - swap the
/// implementation if a different provider is ever needed.
/// </summary>
public interface ISearchDbConnectionFactory
{
    SqliteConnection CreateConnection();
}

public sealed class SearchDbConnectionFactory(string connectionString) : ISearchDbConnectionFactory
{
    public SqliteConnection CreateConnection() => new(connectionString);
}
