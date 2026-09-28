using MediatR;
using Order.Application.Common.Interfaces;
using Order.Domain.ValueObjects;

namespace Order.Application.Orders.Commands.ConfirmOrder;

public sealed record ConfirmOrderCommand(Guid OrderId) : IRequest;

public sealed class ConfirmOrderHandler(IOrderRepository repository, IOrderDbContext db)
    : IRequestHandler<ConfirmOrderCommand>
{
    public async Task Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(new OrderId(request.OrderId), cancellationToken)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} was not found.");

        order.Confirm();
        await db.SaveChangesAsync(cancellationToken);
    }
}
