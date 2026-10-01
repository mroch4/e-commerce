namespace eCommerce.Messaging.Outbox;

/// <summary>
/// Storage abstraction implemented by each service's Infrastructure layer over its own
/// EF Core Outbox table, so the generic <see cref="OutboxDispatcherBackgroundService"/> can
/// publish pending messages without depending on any particular DbContext.
/// </summary>
public interface IOutboxStore
{
    Task<IReadOnlyList<OutboxRecord>> GetUnprocessedAsync(int batchSize, CancellationToken cancellationToken);

    Task MarkProcessedAsync(Guid id, CancellationToken cancellationToken);

    Task MarkFailedAsync(Guid id, string error, CancellationToken cancellationToken);
}
