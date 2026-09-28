using Cart.Application.Common.Options;
using Cart.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cart.Infrastructure.Services;

public sealed class CartExpirationCleanupService(
    IServiceScopeFactory scopeFactory,
    IOptions<CartOptions> options,
    ILogger<CartExpirationCleanupService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(Math.Max(options.Value.CleanupIntervalSeconds, 1));

        using var timer = new PeriodicTimer(interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await RemoveExpiredCartsAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Failed to clean up expired carts.");
            }
        }
    }

    private async Task RemoveExpiredCartsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CartDbContext>();

        var now = DateTimeOffset.UtcNow;
        var expiredCarts = await db.Carts.Where(c => c.ExpiresAt <= now).ToListAsync(cancellationToken);

        if (expiredCarts.Count == 0)
            return;

        db.Carts.RemoveRange(expiredCarts);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Removed {Count} expired cart(s).", expiredCarts.Count);
    }
}
