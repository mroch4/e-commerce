namespace Catalog.Domain.Common;

/// <summary>
/// Marker interface for domain events raised by aggregates. No dependency on any messaging
/// library (e.g. Wolverine) belongs here - infrastructure translates these into Outbox messages.
/// </summary>
public interface IDomainEvent
{
    Guid EventId => Guid.NewGuid();

    DateTimeOffset OccurredOnUtc => DateTimeOffset.UtcNow;
}
