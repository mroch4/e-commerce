namespace Payment.Domain.ValueObjects;

/// <summary>
/// Client-supplied key used to deduplicate retried "initiate payment" requests, so that a network
/// retry against the (simulated) external gateway never results in a double charge.
/// </summary>
public readonly record struct IdempotencyKey(string Value)
{
    public override string ToString() => Value;
}
