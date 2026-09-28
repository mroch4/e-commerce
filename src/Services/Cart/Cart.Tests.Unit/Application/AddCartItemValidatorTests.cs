using Cart.Application.Carts.Commands.AddCartItem;
using FluentAssertions;

namespace Cart.Tests.Unit.Application;

public class AddCartItemValidatorTests
{
    private readonly AddCartItemValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_HasNoErrors()
    {
        var command = new AddCartItemCommand(Guid.NewGuid(), Guid.NewGuid(), "Widget", 9.99m, 1);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyProductName_HasError()
    {
        var command = new AddCartItemCommand(Guid.NewGuid(), Guid.NewGuid(), string.Empty, 9.99m, 1);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithNegativeUnitPrice_HasError()
    {
        var command = new AddCartItemCommand(Guid.NewGuid(), Guid.NewGuid(), "Widget", -1m, 1);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithZeroQuantity_HasError()
    {
        var command = new AddCartItemCommand(Guid.NewGuid(), Guid.NewGuid(), "Widget", 9.99m, 0);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
