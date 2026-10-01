using eCommerce.Contracts.IntegrationEvents;
using MediatR;
using Order.Application.Orders.Commands.CancelOrder;

namespace Order.Api.Messaging;

/// <summary>
/// Wolverine message handler: reacts to Payment failing to capture a charge by cancelling the order.
/// </summary>
public sealed class PaymentFailedIntegrationEventHandler(ISender sender)
{
    public async Task Handle(PaymentFailedIntegrationEvent message, CancellationToken cancellationToken)
    {
        await sender.Send(new CancelOrderCommand(message.OrderId, message.Reason), cancellationToken);
    }
}
