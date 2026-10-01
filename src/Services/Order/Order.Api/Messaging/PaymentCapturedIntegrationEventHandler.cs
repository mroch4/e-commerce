using eCommerce.Contracts.IntegrationEvents;
using MediatR;
using Order.Application.Orders.Commands.ConfirmOrder;
using Order.Application.Orders.Commands.MarkOrderPaid;

namespace Order.Api.Messaging;

/// <summary>
/// Wolverine message handler: reacts to Payment capturing a charge by confirming then marking
/// the order paid (Order's state machine requires Confirmed before Paid).
/// </summary>
public sealed class PaymentCapturedIntegrationEventHandler(ISender sender)
{
    public async Task Handle(PaymentCapturedIntegrationEvent message, CancellationToken cancellationToken)
    {
        await sender.Send(new ConfirmOrderCommand(message.OrderId), cancellationToken);
        await sender.Send(new MarkOrderPaidCommand(message.OrderId), cancellationToken);
    }
}
