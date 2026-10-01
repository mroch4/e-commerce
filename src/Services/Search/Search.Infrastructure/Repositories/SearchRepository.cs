using Dapper;
using Search.Application.Common.Interfaces;
using Search.Domain.Entities;
using Search.Infrastructure.Persistence;

namespace Search.Infrastructure.Repositories;

public sealed class SearchRepository(ISearchDbConnectionFactory connectionFactory) : ISearchRepository
{
    public async Task<ProductSearchDocument?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var row = await connection.QuerySingleOrDefaultAsync<ProductSearchDocumentRow>(
            new CommandDefinition(
                """
                SELECT ProductId, Name, Description, Category, Price, InStock, UpdatedAt
                FROM ProductSearchDocuments
                WHERE ProductId = @ProductId
                """,
                new { ProductId = productId.ToString() },
                cancellationToken: cancellationToken));

        return row?.ToDomain();
    }

    public async Task UpsertAsync(ProductSearchDocument document, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                INSERT INTO ProductSearchDocuments (ProductId, Name, Description, Category, Price, InStock, UpdatedAt)
                VALUES (@ProductId, @Name, @Description, @Category, @Price, @InStock, @UpdatedAt)
                ON CONFLICT(ProductId) DO UPDATE SET
                    Name = excluded.Name,
                    Description = excluded.Description,
                    Category = excluded.Category,
                    Price = excluded.Price,
                    InStock = excluded.InStock,
                    UpdatedAt = excluded.UpdatedAt
                """,
                new
                {
                    ProductId = document.ProductId.ToString(),
                    document.Name,
                    document.Description,
                    document.Category,
                    Price = document.Price.ToString("F2"),
                    InStock = document.InStock ? 1 : 0,
                    UpdatedAt = document.UpdatedAt.ToString("O")
                },
                cancellationToken: cancellationToken));
    }

    public async Task DeleteAsync(Guid productId, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(
                "DELETE FROM ProductSearchDocuments WHERE ProductId = @ProductId",
                new { ProductId = productId.ToString() },
                cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<ProductSearchDocument>> SearchAsync(string queryText, int page, int pageSize, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var pattern = $"%{queryText}%";
        var offset = (page - 1) * pageSize;

        var rows = await connection.QueryAsync<ProductSearchDocumentRow>(
            new CommandDefinition(
                """
                SELECT ProductId, Name, Description, Category, Price, InStock, UpdatedAt
                FROM ProductSearchDocuments
                WHERE Name LIKE @Pattern OR Description LIKE @Pattern OR Category LIKE @Pattern
                ORDER BY Name
                LIMIT @PageSize OFFSET @Offset
                """,
                new { Pattern = pattern, PageSize = pageSize, Offset = offset },
                cancellationToken: cancellationToken));

        return rows.Select(r => r.ToDomain()).ToList();
    }

    private sealed record ProductSearchDocumentRow(
        string ProductId,
        string Name,
        string Description,
        string Category,
        string Price,
        int InStock,
        string UpdatedAt)
    {
        public ProductSearchDocument ToDomain() =>
            ProductSearchDocument.Load(
                Guid.Parse(ProductId),
                Name,
                Description,
                Category,
                decimal.Parse(Price),
                InStock != 0,
                DateTimeOffset.Parse(UpdatedAt));
    }
}
