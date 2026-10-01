using Catalog.Domain.Common;

namespace Catalog.Domain.Events;

/// <summary>Raised when a product is created, has its details updated, or is reactivated.</summary>
public sealed record ProductUpserted(Guid ProductId) : IDomainEvent;

/// <summary>Raised when a product is deactivated and should no longer be discoverable.</summary>
public sealed record ProductRemoved(Guid ProductId) : IDomainEvent;
