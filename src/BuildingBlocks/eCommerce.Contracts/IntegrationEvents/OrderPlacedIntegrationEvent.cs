namespace eCommerce.Contracts.IntegrationEvents;

/// <summary>
/// Published by Order when an order is placed and needs to be paid. Consumed by Payment to
/// kick off the payment saga (see <see cref="PaymentCapturedIntegrationEvent"/>/
/// <see cref="PaymentFailedIntegrationEvent"/> for the reply leg).
/// </summary>
public sealed record OrderPlacedIntegrationEvent(
    Guid EventId,
    DateTimeOffset OccurredOnUtc,
    Guid OrderId,
    Guid CustomerId,
    decimal Amount,
    string Currency) : IIntegrationEvent;
