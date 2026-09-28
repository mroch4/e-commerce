using Catalog.Domain.Entities;
using Catalog.Domain.Exceptions;
using FluentAssertions;

namespace Catalog.Tests.Unit.Domain;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_SetsExpectedProperties()
    {
        var categoryId = Guid.NewGuid();

        var product = Product.Create("Widget", "A useful widget", 9.99m, "SKU-1", categoryId);

        product.Id.Should().NotBeEmpty();
        product.Name.Should().Be("Widget");
        product.Description.Should().Be("A useful widget");
        product.Price.Should().Be(9.99m);
        product.Sku.Should().Be("SKU-1");
        product.CategoryId.Should().Be(categoryId);
        product.IsActive.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithInvalidName_Throws(string name)
    {
        var act = () => Product.Create(name, "desc", 1m, "SKU-1", Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithNegativePrice_Throws()
    {
        var act = () => Product.Create("Widget", "desc", -1m, "SKU-1", Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithoutSku_Throws()
    {
        var act = () => Product.Create("Widget", "desc", 1m, " ", Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void UpdateDetails_WithValidData_UpdatesFieldsAndTimestamp()
    {
        var product = Product.Create("Widget", "desc", 1m, "SKU-1", Guid.NewGuid());
        var newCategoryId = Guid.NewGuid();

        product.UpdateDetails("New Name", "New Description", 5m, newCategoryId);

        product.Name.Should().Be("New Name");
        product.Description.Should().Be("New Description");
        product.Price.Should().Be(5m);
        product.CategoryId.Should().Be(newCategoryId);
        product.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Deactivate_SetsIsActiveFalse()
    {
        var product = Product.Create("Widget", "desc", 1m, "SKU-1", Guid.NewGuid());

        product.Deactivate();

        product.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Activate_SetsIsActiveTrue()
    {
        var product = Product.Create("Widget", "desc", 1m, "SKU-1", Guid.NewGuid());
        product.Deactivate();

        product.Activate();

        product.IsActive.Should().BeTrue();
    }
}
