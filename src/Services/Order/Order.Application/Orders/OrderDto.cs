using Order.Domain.Entities;

namespace Order.Application.Orders;

public sealed record OrderLineDto(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, string Currency);

public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    OrderStatus Status,
    decimal TotalAmount,
    string Currency,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<OrderLineDto> Lines);
