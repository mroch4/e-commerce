using FluentAssertions;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Tests.Unit.Domain;

public class MoneyTests
{
    [Fact]
    public void Add_WithSameCurrency_SumsAmounts()
    {
        var result = new Money(10m, "USD") + new Money(5m, "USD");

        result.Should().Be(new Money(15m, "USD"));
    }

    [Fact]
    public void Add_WithDifferentCurrencies_Throws()
    {
        var act = () => new Money(10m, "USD") + new Money(5m, "EUR");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Multiply_ByQuantity_ScalesAmount()
    {
        var result = new Money(10m, "USD") * 3;

        result.Should().Be(new Money(30m, "USD"));
    }
}
