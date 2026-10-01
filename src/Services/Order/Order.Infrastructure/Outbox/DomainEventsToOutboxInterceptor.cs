using System.Text.Json;
using eCommerce.Contracts.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Order.Domain.Events;

namespace Order.Infrastructure.Outbox;

/// <summary>
/// Collects cross-service-relevant domain events raised by tracked
/// <see cref="Order.Domain.Entities.Order"/> aggregates, maps them to <see cref="IIntegrationEvent"/>s
/// (see eCommerce.Contracts), and writes them as <see cref="OutboxMessage"/> rows in the same
/// <c>SaveChanges</c> transaction, then clears the events off the aggregate so they aren't
/// re-published on the next save. Domain events with no external consumers (OrderConfirmed,
/// OrderShipped, etc.) are intentionally left un-published.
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

        var outboxMessages = aggregates
            .SelectMany(order => order.DomainEvents.Select(domainEvent => MapToIntegrationEvent(order, domainEvent)))
            .OfType<IIntegrationEvent>()
            .Select(integrationEvent => new OutboxMessage
            {
                Id = Guid.NewGuid(),
                OccurredOnUtc = integrationEvent.OccurredOnUtc,
                Type = integrationEvent.GetType().AssemblyQualifiedName!,
                Content = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType())
            });

        context.Set<OutboxMessage>().AddRange(outboxMessages);

        foreach (var order in aggregates)
            order.ClearDomainEvents();
    }

    private static IIntegrationEvent? MapToIntegrationEvent(Order.Domain.Entities.Order order, Order.Domain.Common.IDomainEvent domainEvent)
    {
        return domainEvent switch
        {
            OrderPlaced placed => new OrderPlacedIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.OccurredOnUtc,
                placed.OrderId.Value,
                placed.CustomerId.Value,
                order.Total.Amount,
                order.Total.Currency),
            _ => null
        };
    }
}
