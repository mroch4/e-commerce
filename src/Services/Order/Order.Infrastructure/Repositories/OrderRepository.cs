using Microsoft.EntityFrameworkCore;
using Order.Application.Common.Interfaces;
using Order.Domain.ValueObjects;
using Order.Infrastructure.Persistence;

namespace Order.Infrastructure.Repositories;

public sealed class OrderRepository(OrderDbContext db) : IOrderRepository
{
    public Task<Order.Domain.Entities.Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken) =>
        db.Orders.AsTracking().Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public void Add(Order.Domain.Entities.Order order) => db.Orders.Add(order);
}
