using Inventory.Domain.Exceptions;

namespace Inventory.Application.Common;

/// <summary>
/// Retries a unit of work a limited number of times when it fails due to an optimistic
/// concurrency conflict (another writer updated the row between read and write).
/// </summary>
public static class ConcurrencyRetry
{
    public static async Task ExecuteAsync(int maxRetries, Func<Task> action)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                await action();
                return;
            }
            catch (ConcurrencyException) when (attempt < maxRetries)
            {
                // retry with a fresh read of the current row
            }
        }
    }
}
