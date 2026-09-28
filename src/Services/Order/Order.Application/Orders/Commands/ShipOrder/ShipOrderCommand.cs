using MediatR;
using Order.Application.Common.Interfaces;
using Order.Domain.ValueObjects;

namespace Order.Application.Orders.Commands.ShipOrder;

public sealed record ShipOrderCommand(Guid OrderId) : IRequest;

public sealed class ShipOrderHandler(IOrderRepository repository, IOrderDbContext db)
    : IRequestHandler<ShipOrderCommand>
{
    public async Task Handle(ShipOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(new OrderId(request.OrderId), cancellationToken)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} was not found.");

        order.Ship();
        await db.SaveChangesAsync(cancellationToken);
    }
}
