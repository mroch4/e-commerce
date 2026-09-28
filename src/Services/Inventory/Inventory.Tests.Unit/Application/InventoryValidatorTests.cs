using FluentAssertions;
using Inventory.Application.InventoryItems.Commands.AdjustStock;
using Inventory.Application.InventoryItems.Commands.CreateInventoryItem;

namespace Inventory.Tests.Unit.Application;

public class InventoryValidatorTests
{
    [Fact]
    public void CreateInventoryItemValidator_WithValidCommand_HasNoErrors()
    {
        var validator = new CreateInventoryItemValidator();
        var command = new CreateInventoryItemCommand(Guid.NewGuid(), 10);

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateInventoryItemValidator_WithEmptyProductId_HasError()
    {
        var validator = new CreateInventoryItemValidator();
        var command = new CreateInventoryItemCommand(Guid.Empty, 10);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateInventoryItemValidator_WithNegativeInitialQuantity_HasError()
    {
        var validator = new CreateInventoryItemValidator();
        var command = new CreateInventoryItemCommand(Guid.NewGuid(), -1);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AdjustStockValidator_WithValidCommand_HasNoErrors()
    {
        var validator = new AdjustStockValidator();
        var command = new AdjustStockCommand(Guid.NewGuid(), 5);

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void AdjustStockValidator_WithZeroDelta_HasError()
    {
        var validator = new AdjustStockValidator();
        var command = new AdjustStockCommand(Guid.NewGuid(), 0);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
