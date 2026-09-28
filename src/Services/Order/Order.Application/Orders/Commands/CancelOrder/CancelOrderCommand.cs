using MediatR;
using Order.Application.Common.Interfaces;
using Order.Domain.ValueObjects;

namespace Order.Application.Orders.Commands.CancelOrder;

public sealed record CancelOrderCommand(Guid OrderId, string Reason) : IRequest;

public sealed class CancelOrderHandler(IOrderRepository repository, IOrderDbContext db)
    : IRequestHandler<CancelOrderCommand>
{
    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(new OrderId(request.OrderId), cancellationToken)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} was not found.");

        order.Cancel(request.Reason);
        await db.SaveChangesAsync(cancellationToken);
    }
}
