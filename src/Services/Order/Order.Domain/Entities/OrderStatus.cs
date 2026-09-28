namespace Order.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Paid,
    Cancelled,
    Shipped,
    Completed
}
