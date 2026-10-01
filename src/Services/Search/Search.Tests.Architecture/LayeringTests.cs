using FluentAssertions;
using NetArchTest.Rules;
using Search.Domain.Entities;

namespace Search.Tests.Architecture;

public class LayeringTests
{
    [Fact]
    public void Domain_Should_Not_Reference_Other_Layers()
    {
        var result = Types.InAssembly(typeof(ProductSearchDocument).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Search.Application",
                "Search.Infrastructure",
                "Search.Api",
                "Dapper",
                "MediatR")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(Search.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Search.Infrastructure", "Search.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_Api()
    {
        var result = Types.InAssembly(typeof(Search.Infrastructure.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Search.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    private static string FormatFailures(TestResult result) =>
        result.FailingTypes is null
            ? string.Empty
            : string.Join(", ", result.FailingTypes.Select(t => t.FullName));
}
