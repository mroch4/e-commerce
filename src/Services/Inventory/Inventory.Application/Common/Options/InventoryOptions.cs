namespace Inventory.Application.Common.Options;

public sealed class InventoryOptions
{
    public const string SectionName = "Inventory";

    /// <summary>
    /// Number of times a command is retried against the current row after an optimistic
    /// concurrency conflict before giving up and surfacing a 409 to the caller.
    /// </summary>
    public int MaxConcurrencyRetries { get; set; } = 3;
}
