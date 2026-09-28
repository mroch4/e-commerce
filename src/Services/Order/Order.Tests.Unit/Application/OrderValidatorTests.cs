using FluentAssertions;
using Order.Application.Orders;
using Order.Application.Orders.Commands.CancelOrder;
using Order.Application.Orders.Commands.PlaceOrder;

namespace Order.Tests.Unit.Application;

public class OrderValidatorTests
{
    [Fact]
    public void PlaceOrderValidator_WithValidCommand_HasNoErrors()
    {
        var validator = new PlaceOrderValidator();
        var command = new PlaceOrderCommand(
            Guid.NewGuid(),
            [new OrderLineDto(Guid.NewGuid(), "Widget", 1, 10m, "USD")]);

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void PlaceOrderValidator_WithEmptyCustomerId_HasError()
    {
        var validator = new PlaceOrderValidator();
        var command = new PlaceOrderCommand(
            Guid.Empty,
            [new OrderLineDto(Guid.NewGuid(), "Widget", 1, 10m, "USD")]);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void PlaceOrderValidator_WithNoLines_HasError()
    {
        var validator = new PlaceOrderValidator();
        var command = new PlaceOrderCommand(Guid.NewGuid(), []);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void PlaceOrderValidator_WithInvalidLine_HasError()
    {
        var validator = new PlaceOrderValidator();
        var command = new PlaceOrderCommand(
            Guid.NewGuid(),
            [new OrderLineDto(Guid.NewGuid(), "", 0, -1m, "")]);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CancelOrderValidator_WithValidCommand_HasNoErrors()
    {
        var validator = new CancelOrderValidator();
        var command = new CancelOrderCommand(Guid.NewGuid(), "Changed my mind.");

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CancelOrderValidator_WithEmptyReason_HasError()
    {
        var validator = new CancelOrderValidator();
        var command = new CancelOrderCommand(Guid.NewGuid(), "");

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
