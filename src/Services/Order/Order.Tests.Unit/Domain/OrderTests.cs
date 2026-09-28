using FluentAssertions;
using Order.Domain.Entities;
using Order.Domain.Events;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Tests.Unit.Domain;

public class OrderTests
{
    private static OrderLine CreateLine(int quantity = 1, decimal unitPrice = 10m, string currency = "USD") =>
        OrderLine.Create(new ProductId(Guid.NewGuid()), "Widget", quantity, new Money(unitPrice, currency));

    [Fact]
    public void Place_WithAtLeastOneLine_SetsExpectedPropertiesAndRaisesOrderPlaced()
    {
        var customerId = new CustomerId(Guid.NewGuid());
        var line = CreateLine();

        var order = Order.Domain.Entities.Order.Place(customerId, [line]);

        order.CustomerId.Should().Be(customerId);
        order.Status.Should().Be(OrderStatus.Pending);
        order.Lines.Should().ContainSingle().Which.Should().Be(line);
        order.DomainEvents.Should().ContainSingle(e => e is OrderPlaced);
    }

    [Fact]
    public void Place_WithNoLines_Throws()
    {
        var act = () => Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), []);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Total_SumsLineTotals()
    {
        var order = Order.Domain.Entities.Order.Place(
            new CustomerId(Guid.NewGuid()),
            [CreateLine(quantity: 2, unitPrice: 10m), CreateLine(quantity: 1, unitPrice: 5m)]);

        order.Total.Amount.Should().Be(25m);
        order.Total.Currency.Should().Be("USD");
    }

    [Fact]
    public void Confirm_FromPending_TransitionsToConfirmed()
    {
        var order = Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), [CreateLine()]);

        order.Confirm();

        order.Status.Should().Be(OrderStatus.Confirmed);
        order.DomainEvents.Should().Contain(e => e is OrderConfirmed);
    }

    [Fact]
    public void Confirm_FromNonPending_Throws()
    {
        var order = Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), [CreateLine()]);
        order.Confirm();

        var act = order.Confirm;

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void MarkPaid_FromConfirmed_TransitionsToPaid()
    {
        var order = Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), [CreateLine()]);
        order.Confirm();

        order.MarkPaid();

        order.Status.Should().Be(OrderStatus.Paid);
    }

    [Fact]
    public void MarkPaid_FromPending_Throws()
    {
        var order = Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), [CreateLine()]);

        var act = order.MarkPaid;

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancel_FromPending_TransitionsToCancelled()
    {
        var order = Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), [CreateLine()]);

        order.Cancel("Customer changed their mind.");

        order.Status.Should().Be(OrderStatus.Cancelled);
        order.DomainEvents.Should().Contain(e => e is OrderCancelled);
    }

    [Fact]
    public void Cancel_AfterCompleted_Throws()
    {
        var order = Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), [CreateLine()]);
        order.Confirm();
        order.MarkPaid();
        order.Ship();
        order.Complete();

        var act = () => order.Cancel("Too late.");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Ship_FromPaid_TransitionsToShipped()
    {
        var order = Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), [CreateLine()]);
        order.Confirm();
        order.MarkPaid();

        order.Ship();

        order.Status.Should().Be(OrderStatus.Shipped);
    }

    [Fact]
    public void Complete_FromShipped_TransitionsToCompleted()
    {
        var order = Order.Domain.Entities.Order.Place(new CustomerId(Guid.NewGuid()), [CreateLine()]);
        order.Confirm();
        order.MarkPaid();
        order.Ship();

        order.Complete();

        order.Status.Should().Be(OrderStatus.Completed);
        order.DomainEvents.Should().Contain(e => e is OrderCompleted);
    }
}
