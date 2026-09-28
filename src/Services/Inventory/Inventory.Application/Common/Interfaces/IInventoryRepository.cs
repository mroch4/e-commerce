using Inventory.Domain.Entities;

namespace Inventory.Application.Common.Interfaces;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken);

    Task InsertAsync(InventoryItem item, CancellationToken cancellationToken);

    /// <summary>
    /// Persists changes to an existing item using optimistic concurrency: the update only
    /// succeeds if the row's current version still matches <paramref name="expectedVersion"/>.
    /// Throws <see cref="Domain.Exceptions.ConcurrencyException"/> if no row was affected.
    /// </summary>
    Task UpdateAsync(InventoryItem item, int expectedVersion, CancellationToken cancellationToken);
}
