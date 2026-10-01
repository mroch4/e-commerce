namespace eCommerce.Contracts.IntegrationEvents;

/// <summary>
/// Published by Catalog whenever a product is created, its details are updated, or it is
/// (re)activated. Consumed by Search to upsert the corresponding denormalized search document.
/// </summary>
public sealed record ProductUpsertedIntegrationEvent(
    Guid EventId,
    DateTimeOffset OccurredOnUtc,
    Guid ProductId,
    string Name,
    string Description,
    string Category,
    decimal Price,
    bool IsActive) : IIntegrationEvent;
