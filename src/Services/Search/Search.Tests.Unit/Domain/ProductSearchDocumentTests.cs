using FluentAssertions;
using Search.Domain.Entities;
using Search.Domain.Exceptions;

namespace Search.Tests.Unit.Domain;

public class ProductSearchDocumentTests
{
    [Fact]
    public void Create_WithValidData_CreatesDocument()
    {
        var document = ProductSearchDocument.Create(
            Guid.NewGuid(), "Widget", "A useful widget", "Tools", 9.99m, true, DateTimeOffset.UtcNow);

        document.Name.Should().Be("Widget");
        document.InStock.Should().BeTrue();
    }

    [Fact]
    public void Create_WithEmptyProductId_Throws()
    {
        var act = () => ProductSearchDocument.Create(
            Guid.Empty, "Widget", "A useful widget", "Tools", 9.99m, true, DateTimeOffset.UtcNow);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithNegativePrice_Throws()
    {
        var act = () => ProductSearchDocument.Create(
            Guid.NewGuid(), "Widget", "A useful widget", "Tools", -1m, true, DateTimeOffset.UtcNow);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Update_WithValidData_UpdatesFields()
    {
        var document = ProductSearchDocument.Create(
            Guid.NewGuid(), "Widget", "A useful widget", "Tools", 9.99m, true, DateTimeOffset.UtcNow);

        document.Update("Widget Pro", "An even better widget", "Tools", 14.99m, false, DateTimeOffset.UtcNow);

        document.Name.Should().Be("Widget Pro");
        document.Price.Should().Be(14.99m);
        document.InStock.Should().BeFalse();
    }
}
