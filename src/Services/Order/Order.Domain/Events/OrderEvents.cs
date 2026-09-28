using Order.Domain.Common;
using Order.Domain.ValueObjects;

namespace Order.Domain.Events;

public sealed record OrderPlaced(OrderId OrderId, CustomerId CustomerId) : IDomainEvent;

public sealed record OrderConfirmed(OrderId OrderId) : IDomainEvent;

public sealed record OrderPaid(OrderId OrderId) : IDomainEvent;

public sealed record OrderCancelled(OrderId OrderId, string Reason) : IDomainEvent;

public sealed record OrderShipped(OrderId OrderId) : IDomainEvent;

public sealed record OrderCompleted(OrderId OrderId) : IDomainEvent;
