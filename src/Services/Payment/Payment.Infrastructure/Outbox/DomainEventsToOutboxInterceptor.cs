using System.Text.Json;
using eCommerce.Contracts.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Payment.Domain.Events;

namespace Payment.Infrastructure.Outbox;

/// <summary>
/// Collects domain events raised by tracked <see cref="Payment.Domain.Entities.Payment"/> aggregates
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

        var aggregates = context.ChangeTracker.Entries<Payment.Domain.Entities.Payment>()
            .Select(entry => entry.Entity)
            .Where(payment => payment.DomainEvents.Count > 0)
            .ToList();

        if (aggregates.Count == 0)
            return;

        var outboxMessages = aggregates
            .SelectMany(payment => payment.DomainEvents.Select(domainEvent => MapToIntegrationEvent(payment, domainEvent)))
            .OfType<IIntegrationEvent>()
            .Select(integrationEvent => new OutboxMessage
            {
                Id = Guid.NewGuid(),
                OccurredOnUtc = integrationEvent.OccurredOnUtc,
                Type = integrationEvent.GetType().AssemblyQualifiedName!,
                Content = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType())
            });

        context.Set<OutboxMessage>().AddRange(outboxMessages);

        foreach (var payment in aggregates)
            payment.ClearDomainEvents();
    }

    private static IIntegrationEvent? MapToIntegrationEvent(Payment.Domain.Entities.Payment payment, Payment.Domain.Common.IDomainEvent domainEvent)
    {
        return domainEvent switch
        {
            PaymentCaptured captured => new PaymentCapturedIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.OccurredOnUtc,
                captured.PaymentId.Value,
                payment.OrderId.Value),
            PaymentFailed failed => new PaymentFailedIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.OccurredOnUtc,
                failed.PaymentId.Value,
                payment.OrderId.Value,
                failed.Reason),
            _ => null
        };
    }
}
