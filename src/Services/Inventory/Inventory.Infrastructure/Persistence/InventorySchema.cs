namespace Inventory.Infrastructure.Persistence;

public static class InventorySchema
{
    public const string CreateTableSql = """
        CREATE TABLE IF NOT EXISTS InventoryItems (
            ProductId TEXT NOT NULL PRIMARY KEY,
            QuantityOnHand INTEGER NOT NULL,
            QuantityReserved INTEGER NOT NULL,
            Version INTEGER NOT NULL
        );
        """;

    public static async Task EnsureCreatedAsync(IInventoryDbConnectionFactory connectionFactory, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = connection.CreateCommand();
        command.CommandText = CreateTableSql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
