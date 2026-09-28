using MediatR;
using Order.Application.Common.Interfaces;
using Order.Domain.ValueObjects;

namespace Order.Application.Orders.Commands.CompleteOrder;

public sealed record CompleteOrderCommand(Guid OrderId) : IRequest;

public sealed class CompleteOrderHandler(IOrderRepository repository, IOrderDbContext db)
    : IRequestHandler<CompleteOrderCommand>
{
    public async Task Handle(CompleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(new OrderId(request.OrderId), cancellationToken)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} was not found.");

        order.Complete();
        await db.SaveChangesAsync(cancellationToken);
    }
}
