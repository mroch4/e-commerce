namespace Search.Infrastructure.Persistence;

public static class SearchSchema
{
    public const string CreateTableSql = """
        CREATE TABLE IF NOT EXISTS ProductSearchDocuments (
            ProductId TEXT NOT NULL PRIMARY KEY,
            Name TEXT NOT NULL,
            Description TEXT NOT NULL,
            Category TEXT NOT NULL,
            Price TEXT NOT NULL,
            InStock INTEGER NOT NULL,
            UpdatedAt TEXT NOT NULL
        );
        """;

    public static async Task EnsureCreatedAsync(ISearchDbConnectionFactory connectionFactory, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = connection.CreateCommand();
        command.CommandText = CreateTableSql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
