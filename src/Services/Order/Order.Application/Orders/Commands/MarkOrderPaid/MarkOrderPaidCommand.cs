using MediatR;
using Order.Application.Common.Interfaces;
using Order.Domain.ValueObjects;

namespace Order.Application.Orders.Commands.MarkOrderPaid;

public sealed record MarkOrderPaidCommand(Guid OrderId) : IRequest;

public sealed class MarkOrderPaidHandler(IOrderRepository repository, IOrderDbContext db)
    : IRequestHandler<MarkOrderPaidCommand>
{
    public async Task Handle(MarkOrderPaidCommand request, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(new OrderId(request.OrderId), cancellationToken)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} was not found.");

        order.MarkPaid();
        await db.SaveChangesAsync(cancellationToken);
    }
}
