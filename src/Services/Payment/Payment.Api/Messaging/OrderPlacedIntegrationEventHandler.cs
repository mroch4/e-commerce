using eCommerce.Contracts.IntegrationEvents;
using MediatR;
using Payment.Application.Payments.Commands.InitiatePayment;

namespace Payment.Api.Messaging;

/// <summary>
/// Wolverine message handler: reacts to Order placing an order by kicking off the payment saga.
/// The order id is used as the idempotency key so retried/duplicate deliveries of this event
/// don't create duplicate charges.
/// </summary>
public sealed class OrderPlacedIntegrationEventHandler(ISender sender)
{
    public async Task Handle(OrderPlacedIntegrationEvent message, CancellationToken cancellationToken)
    {
        await sender.Send(
            new InitiatePaymentCommand(message.OrderId, message.Amount, message.Currency, message.OrderId.ToString()),
            cancellationToken);
    }
}
