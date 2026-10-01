namespace Catalog.Infrastructure.Outbox;

/// <summary>
/// Outbox row persisted in the same transaction as the aggregate change that raised the domain
/// event(s). A separate background dispatcher (see eCommerce.Messaging's
/// OutboxDispatcherBackgroundService) publishes these and marks them processed - this keeps
/// state change + event persistence atomic without requiring a distributed transaction or
/// message broker at write time.
/// </summary>
public sealed class OutboxMessage
{
    public Guid Id { get; init; }
    public DateTimeOffset OccurredOnUtc { get; init; }
    public string Type { get; init; } = null!;
    public string Content { get; init; } = null!;
    public DateTimeOffset? ProcessedOnUtc { get; set; }
    public string? Error { get; set; }
}
