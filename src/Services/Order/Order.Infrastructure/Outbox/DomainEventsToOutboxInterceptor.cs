using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Order.Infrastructure.Outbox;

/// <summary>
/// Collects domain events raised by tracked <see cref="Order.Domain.Entities.Order"/> aggregates
/// and writes them as <see cref="OutboxMessage"/> rows in the same <c>SaveChanges</c> transaction,
/// then clears the events off the aggregate so they aren't re-published on the next save.
/// </summary>
public sealed class DomainEventsToOutboxInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        AddOutboxMessages(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        AddOutboxMessages(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void AddOutboxMessages(DbContext? context)
    {
        if (context is null)
            return;

        var aggregates = context.ChangeTracker.Entries<Order.Domain.Entities.Order>()
            .Select(entry => entry.Entity)
            .Where(order => order.DomainEvents.Count > 0)
            .ToList();

        if (aggregates.Count == 0)
            return;

        var outboxMessages = aggregates.SelectMany(order => order.DomainEvents.Select(domainEvent => new OutboxMessage
        {
            Id = Guid.NewGuid(),
            OccurredOnUtc = domainEvent.OccurredOnUtc,
            Type = domainEvent.GetType().AssemblyQualifiedName!,
            Content = JsonSerializer.Serialize(domainEvent, domainEvent.GetType())
        }));

        context.Set<OutboxMessage>().AddRange(outboxMessages);

        foreach (var order in aggregates)
            order.ClearDomainEvents();
    }
}
