using FluentAssertions;
using Search.Application.SearchDocuments.Commands.IndexProduct;
using Search.Application.SearchDocuments.Queries.SearchProducts;

namespace Search.Tests.Unit.Application;

public class SearchValidatorTests
{
    [Fact]
    public void IndexProductValidator_WithValidCommand_HasNoErrors()
    {
        var validator = new IndexProductValidator();
        var command = new IndexProductCommand(Guid.NewGuid(), "Widget", "Desc", "Tools", 9.99m, true);

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void IndexProductValidator_WithEmptyName_HasErrors()
    {
        var validator = new IndexProductValidator();
        var command = new IndexProductCommand(Guid.NewGuid(), string.Empty, "Desc", "Tools", 9.99m, true);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void SearchProductsValidator_WithEmptyQueryText_HasErrors()
    {
        var validator = new SearchProductsValidator();
        var query = new SearchProductsQuery(string.Empty, 1, 20);

        var result = validator.Validate(query);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void SearchProductsValidator_WithValidQuery_HasNoErrors()
    {
        var validator = new SearchProductsValidator();
        var query = new SearchProductsQuery("widget", 1, 20);

        var result = validator.Validate(query);

        result.IsValid.Should().BeTrue();
    }
}
