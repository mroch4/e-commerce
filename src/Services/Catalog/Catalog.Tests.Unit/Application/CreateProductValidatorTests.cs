using Catalog.Application.Products.Commands.CreateProduct;
using FluentAssertions;

namespace Catalog.Tests.Unit.Application;

public class CreateProductValidatorTests
{
    private readonly CreateProductValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_HasNoErrors()
    {
        var command = new CreateProductCommand("Widget", "desc", 9.99m, "SKU-1", Guid.NewGuid());

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyName_HasError()
    {
        var command = new CreateProductCommand("", "desc", 9.99m, "SKU-1", Guid.NewGuid());

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductCommand.Name));
    }

    [Fact]
    public void Validate_WithNegativePrice_HasError()
    {
        var command = new CreateProductCommand("Widget", "desc", -1m, "SKU-1", Guid.NewGuid());

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductCommand.Price));
    }

    [Fact]
    public void Validate_WithEmptyCategoryId_HasError()
    {
        var command = new CreateProductCommand("Widget", "desc", 9.99m, "SKU-1", Guid.Empty);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductCommand.CategoryId));
    }
}
