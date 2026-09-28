using Microsoft.Data.Sqlite;

namespace Inventory.Infrastructure.Persistence;

/// <summary>
/// Creates ADO.NET connections for Dapper. Kept minimal (SQLite-only) - swap the
/// implementation if a different provider is ever needed.
/// </summary>
public interface IInventoryDbConnectionFactory
{
    SqliteConnection CreateConnection();
}

public sealed class InventoryDbConnectionFactory(string connectionString) : IInventoryDbConnectionFactory
{
    public SqliteConnection CreateConnection() => new(connectionString);
}
