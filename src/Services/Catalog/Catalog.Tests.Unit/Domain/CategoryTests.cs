using Catalog.Domain.Entities;
using Catalog.Domain.Exceptions;
using FluentAssertions;

namespace Catalog.Tests.Unit.Domain;

public class CategoryTests
{
    [Fact]
    public void Create_WithValidName_SetsProperties()
    {
        var category = Category.Create("Electronics");

        category.Id.Should().NotBeEmpty();
        category.Name.Should().Be("Electronics");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithInvalidName_Throws(string name)
    {
        var act = () => Category.Create(name);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Rename_WithValidName_UpdatesName()
    {
        var category = Category.Create("Electronics");

        category.Rename("Home Electronics");

        category.Name.Should().Be("Home Electronics");
    }
}
