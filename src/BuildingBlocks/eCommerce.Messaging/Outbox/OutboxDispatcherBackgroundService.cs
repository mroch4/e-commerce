using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace eCommerce.Messaging.Outbox;

/// <summary>
/// Polls a service's <see cref="IOutboxStore"/> for unprocessed rows and publishes each one via
/// Wolverine, so the write side (EF SaveChanges + Outbox row in the same transaction) stays
/// decoupled from broker availability - if RabbitMQ is briefly down, rows simply remain
/// unprocessed and get retried on the next poll.
/// </summary>
public sealed class OutboxDispatcherBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxDispatcherBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);
    private const int BatchSize = 20;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DispatchPendingAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Outbox dispatch iteration failed.");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task DispatchPendingAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<IOutboxStore>();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        var pending = await store.GetUnprocessedAsync(BatchSize, cancellationToken);

        foreach (var record in pending)
        {
            try
            {
                var messageType = Type.GetType(record.Type)
                    ?? throw new InvalidOperationException($"Could not resolve outbox message type '{record.Type}'.");

                var message = JsonSerializer.Deserialize(record.Content, messageType)
                    ?? throw new InvalidOperationException($"Could not deserialize outbox message '{record.Id}'.");

                await bus.PublishAsync(message);
                await store.MarkProcessedAsync(record.Id, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to publish outbox message {OutboxMessageId}.", record.Id);
                await store.MarkFailedAsync(record.Id, ex.Message, cancellationToken);
            }
        }
    }
}
