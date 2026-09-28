using MediatR;
using Order.Application.Common.Interfaces;
using Order.Domain.Entities;
using Order.Domain.ValueObjects;

namespace Order.Application.Orders.Commands.PlaceOrder;

public sealed record PlaceOrderCommand(Guid CustomerId, IReadOnlyList<OrderLineDto> Lines) : IRequest<Guid>;

public sealed class PlaceOrderHandler(IOrderRepository repository, IOrderDbContext db)
    : IRequestHandler<PlaceOrderCommand, Guid>
{
    public async Task<Guid> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var lines = request.Lines.Select(l => OrderLine.Create(
            new ProductId(l.ProductId),
            l.ProductName,
            l.Quantity,
            new Money(l.UnitPrice, l.Currency)));

        var order = Order.Domain.Entities.Order.Place(new CustomerId(request.CustomerId), lines);

        repository.Add(order);
        await db.SaveChangesAsync(cancellationToken);

        return order.Id.Value;
    }
}
