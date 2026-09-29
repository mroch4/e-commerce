using Payment.Domain.Common;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Events;

public sealed record PaymentInitiated(PaymentId PaymentId, OrderId OrderId, Money Amount) : IDomainEvent;

public sealed record PaymentAuthorized(PaymentId PaymentId, string GatewayReference) : IDomainEvent;

public sealed record PaymentCaptured(PaymentId PaymentId) : IDomainEvent;

public sealed record PaymentFailed(PaymentId PaymentId, string Reason) : IDomainEvent;

public sealed record PaymentRefunded(PaymentId PaymentId) : IDomainEvent;
