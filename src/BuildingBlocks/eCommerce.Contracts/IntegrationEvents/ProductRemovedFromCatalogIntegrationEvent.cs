namespace eCommerce.Contracts.IntegrationEvents;

/// <summary>
/// Published by Catalog when a product is deactivated and should no longer be discoverable.
/// Consumed by Search to remove the corresponding document from the search index.
/// </summary>
public sealed record ProductRemovedFromCatalogIntegrationEvent(
    Guid EventId,
    DateTimeOffset OccurredOnUtc,
    Guid ProductId) : IIntegrationEvent;
