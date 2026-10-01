namespace eCommerce.Messaging.Outbox;

/// <summary>
/// A single unprocessed (or previously failed) row read from a service's own Outbox table.
/// <see cref="Type"/> is the CLR assembly-qualified name of the integration event stored in
/// <see cref="Content"/> (JSON), so any service can deserialize and publish it generically.
/// </summary>
public sealed record OutboxRecord(Guid Id, string Type, string Content);
