using eCommerce.Messaging.Outbox;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;
using Wolverine.RabbitMQ;

namespace Microsoft.Extensions.Hosting;

/// <summary>
/// Wires Wolverine over a RabbitMQ transport consistently across services: a durable, named
/// listening queue per service bound to a shared topic exchange, so any service can publish an
/// integration event (see eCommerce.Contracts) without knowing who (if anyone) is listening.
/// </summary>
public static class MessagingExtensions
{
    private const string EventsExchange = "ecommerce.events";

    public static IHostApplicationBuilder AddEcommerceMessaging(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("RabbitMq")
            ?? "amqp://guest:guest@localhost:5672";

        var queueName = $"{builder.Environment.ApplicationName.ToLowerInvariant()}.events";

        builder.UseWolverine(opts =>
        {
            opts.UseRabbitMq(new Uri(connectionString)).AutoProvision();

            opts.PublishAllMessages().ToRabbitExchange(EventsExchange, exchange => exchange.BindQueue(queueName));

            opts.ListenToRabbitQueue(queueName);
        });

        builder.Services.AddSingleton<OutboxDispatcherBackgroundService>();
        builder.Services.AddHostedService(sp => sp.GetRequiredService<OutboxDispatcherBackgroundService>());

        return builder;
    }
}
