using eCommerce.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Outbox;

/// <summary>
/// EF Core-backed <see cref="IOutboxStore"/> over Payment's own <see cref="OutboxMessage"/> table,
/// so the generic <see cref="OutboxDispatcherBackgroundService"/> can publish pending integration
/// events without depending on <see cref="PaymentDbContext"/> directly.
/// </summary>
public sealed class EfOutboxStore(PaymentDbContext db) : IOutboxStore
{
    public async Task<IReadOnlyList<OutboxRecord>> GetUnprocessedAsync(int batchSize, CancellationToken cancellationToken)
    {
        return await db.OutboxMessages
            .Where(m => m.ProcessedOnUtc == null && m.Error == null)
            .OrderBy(m => m.OccurredOnUtc)
            .Take(batchSize)
            .Select(m => new OutboxRecord(m.Id, m.Type, m.Content))
            .ToListAsync(cancellationToken);
    }

    public async Task MarkProcessedAsync(Guid id, CancellationToken cancellationToken)
    {
        var message = await db.OutboxMessages.FindAsync([id], cancellationToken);
        if (message is null)
            return;

        message.ProcessedOnUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkFailedAsync(Guid id, string error, CancellationToken cancellationToken)
    {
        var message = await db.OutboxMessages.FindAsync([id], cancellationToken);
        if (message is null)
            return;

        message.Error = error;
        await db.SaveChangesAsync(cancellationToken);
    }
}
