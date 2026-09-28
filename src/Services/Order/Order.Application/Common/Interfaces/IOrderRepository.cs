using Order.Domain.ValueObjects;

namespace Order.Application.Common.Interfaces;

public interface IOrderRepository
{
    Task<Order.Domain.Entities.Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken);
    void Add(Order.Domain.Entities.Order order);
}
