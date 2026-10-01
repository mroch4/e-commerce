using System.Text.Json;
using eCommerce.Contracts.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Catalog.Domain.Events;

namespace Catalog.Infrastructure.Outbox;

/// <summary>
/// Collects cross-service-relevant domain events raised by tracked
/// <see cref="Catalog.Domain.Entities.Product"/> aggregates, maps them to
/// <see cref="IIntegrationEvent"/>s (see eCommerce.Contracts), and writes them as
/// <see cref="OutboxMessage"/> rows in the same <c>SaveChanges</c> transaction, then clears the
/// events off the aggregate so they aren't re-published on the next save.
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

        var aggregates = context.ChangeTracker.Entries<Catalog.Domain.Entities.Product>()
            .Select(entry => entry.Entity)
            .Where(product => product.DomainEvents.Count > 0)
            .ToList();

        if (aggregates.Count == 0)
            return;

        var outboxMessages = aggregates
            .SelectMany(product => product.DomainEvents.Select(domainEvent => MapToIntegrationEvent(product, domainEvent)))
            .OfType<IIntegrationEvent>()
            .Select(integrationEvent => new OutboxMessage
            {
                Id = Guid.NewGuid(),
                OccurredOnUtc = integrationEvent.OccurredOnUtc,
                Type = integrationEvent.GetType().AssemblyQualifiedName!,
                Content = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType())
            });

        context.Set<OutboxMessage>().AddRange(outboxMessages);

        foreach (var product in aggregates)
            product.ClearDomainEvents();
    }

    private static IIntegrationEvent? MapToIntegrationEvent(
        Catalog.Domain.Entities.Product product,
        Catalog.Domain.Common.IDomainEvent domainEvent)
    {
        return domainEvent switch
        {
            ProductUpserted => new ProductUpsertedIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.OccurredOnUtc,
                product.Id,
                product.Name,
                product.Description,
                product.CategoryId.ToString(),
                product.Price,
                product.IsActive),
            ProductRemoved removed => new ProductRemovedFromCatalogIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.OccurredOnUtc,
                removed.ProductId),
            _ => null
        };
    }
}
