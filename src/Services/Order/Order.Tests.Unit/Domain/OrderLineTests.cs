using FluentAssertions;
using Order.Domain.Entities;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Tests.Unit.Domain;

public class OrderLineTests
{
    [Fact]
    public void Create_WithValidData_SetsExpectedProperties()
    {
        var productId = new ProductId(Guid.NewGuid());

        var line = OrderLine.Create(productId, "Widget", 3, new Money(10m, "USD"));

        line.ProductId.Should().Be(productId);
        line.ProductName.Should().Be("Widget");
        line.Quantity.Should().Be(3);
        line.LineTotal.Should().Be(new Money(30m, "USD"));
    }

    [Fact]
    public void Create_WithEmptyProductName_Throws()
    {
        var act = () => OrderLine.Create(new ProductId(Guid.NewGuid()), "", 1, new Money(10m, "USD"));

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithNonPositiveQuantity_Throws()
    {
        var act = () => OrderLine.Create(new ProductId(Guid.NewGuid()), "Widget", 0, new Money(10m, "USD"));

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithNegativeUnitPrice_Throws()
    {
        var act = () => OrderLine.Create(new ProductId(Guid.NewGuid()), "Widget", 1, new Money(-1m, "USD"));

        act.Should().Throw<DomainException>();
    }
}
