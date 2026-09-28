using Dapper;
using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Exceptions;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories;

public sealed class InventoryRepository(IInventoryDbConnectionFactory connectionFactory) : IInventoryRepository
{
    public async Task<InventoryItem?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var row = await connection.QuerySingleOrDefaultAsync<InventoryItemRow>(
            new CommandDefinition(
                """
                SELECT ProductId, QuantityOnHand, QuantityReserved, Version
                FROM InventoryItems
                WHERE ProductId = @ProductId
                """,
                new { ProductId = productId.ToString() },
                cancellationToken: cancellationToken));

        return row is null ? null : row.ToDomain();
    }

    public async Task InsertAsync(InventoryItem item, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                INSERT INTO InventoryItems (ProductId, QuantityOnHand, QuantityReserved, Version)
                VALUES (@ProductId, @QuantityOnHand, @QuantityReserved, @Version)
                """,
                new
                {
                    ProductId = item.ProductId.ToString(),
                    item.QuantityOnHand,
                    item.QuantityReserved,
                    item.Version
                },
                cancellationToken: cancellationToken));
    }

    public async Task UpdateAsync(InventoryItem item, int expectedVersion, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var rowsAffected = await connection.ExecuteAsync(
            new CommandDefinition(
                """
                UPDATE InventoryItems
                SET QuantityOnHand = @QuantityOnHand,
                    QuantityReserved = @QuantityReserved,
                    Version = @Version
                WHERE ProductId = @ProductId AND Version = @ExpectedVersion
                """,
                new
                {
                    ProductId = item.ProductId.ToString(),
                    item.QuantityOnHand,
                    item.QuantityReserved,
                    item.Version,
                    ExpectedVersion = expectedVersion
                },
                cancellationToken: cancellationToken));

        if (rowsAffected == 0)
            throw new ConcurrencyException($"Inventory item {item.ProductId} was modified concurrently; retry the operation.");
    }

    private sealed record InventoryItemRow(string ProductId, int QuantityOnHand, int QuantityReserved, int Version)
    {
        public InventoryItem ToDomain() =>
            InventoryItem.Load(Guid.Parse(ProductId), QuantityOnHand, QuantityReserved, Version);
    }
}
