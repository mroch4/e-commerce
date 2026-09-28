using Order.Domain.Common;
using Order.Domain.Events;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Domain.Entities;

/// <summary>
/// Order aggregate root - the consistency boundary for placing, confirming, paying, cancelling,
/// shipping and completing an order. All state transitions are enforced here; other aggregates
/// (e.g. Inventory, Payment) are referenced by id only and kept eventually consistent via domain
/// events + Outbox.
/// </summary>
public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderLine> _lines = [];

    public CustomerId CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();

    public Money Total => _lines.Aggregate(
        new Money(0, Currency),
        (total, line) => total + line.LineTotal);

    private string Currency => _lines.Count > 0 ? _lines[0].UnitPrice.Currency : "USD";

    private Order() { }

    public static Order Place(CustomerId customerId, IEnumerable<OrderLine> lines)
    {
        var lineList = lines.ToList();

        if (lineList.Count == 0)
            throw new DomainException("Order must have at least one line.");

        var order = new Order
        {
            Id = OrderId.New(),
            CustomerId = customerId,
            Status = OrderStatus.Pending,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        order._lines.AddRange(lineList);
        order.Raise(new OrderPlaced(order.Id, order.CustomerId));

        return order;
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException($"Cannot confirm an order from status {Status}.");

        Status = OrderStatus.Confirmed;
        Raise(new OrderConfirmed(Id));
    }

    public void MarkPaid()
    {
        if (Status != OrderStatus.Confirmed)
            throw new DomainException($"Cannot mark paid from status {Status}.");

        Status = OrderStatus.Paid;
        Raise(new OrderPaid(Id));
    }

    public void Cancel(string reason)
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Completed or OrderStatus.Cancelled)
            throw new DomainException($"Cannot cancel an order from status {Status}.");

        Status = OrderStatus.Cancelled;
        Raise(new OrderCancelled(Id, reason));
    }

    public void Ship()
    {
        if (Status != OrderStatus.Paid)
            throw new DomainException($"Cannot ship an order from status {Status}.");

        Status = OrderStatus.Shipped;
        Raise(new OrderShipped(Id));
    }

    public void Complete()
    {
        if (Status != OrderStatus.Shipped)
            throw new DomainException($"Cannot complete an order from status {Status}.");

        Status = OrderStatus.Completed;
        Raise(new OrderCompleted(Id));
    }
}
