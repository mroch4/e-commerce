using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.Application.Common.Interfaces;

namespace Order.Application.Orders.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto?>;

public sealed class GetOrderByIdHandler(IOrderDbContext db) : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    public Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken) =>
        db.Orders.AsNoTracking()
            .Where(o => o.Id.Value == request.Id)
            .Select(o => new OrderDto(
                o.Id.Value,
                o.CustomerId.Value,
                o.Status,
                o.Total.Amount,
                o.Total.Currency,
                o.CreatedAtUtc,
                o.Lines.Select(l => new OrderLineDto(
                    l.ProductId.Value,
                    l.ProductName,
                    l.Quantity,
                    l.UnitPrice.Amount,
                    l.UnitPrice.Currency)).ToList()))
            .FirstOrDefaultAsync(cancellationToken);
}
