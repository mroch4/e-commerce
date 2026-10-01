namespace eCommerce.Contracts.IntegrationEvents;

/// <summary>
/// Marker for messages that cross a service boundary over the broker (as opposed to a service's
/// internal domain events). Integration events are stable, versioned contracts shared by publisher
/// and subscriber(s) - they intentionally carry only primitive/DTO-friendly data, never domain types.
/// </summary>
public interface IIntegrationEvent
{
    Guid EventId { get; }

    DateTimeOffset OccurredOnUtc { get; }
}
