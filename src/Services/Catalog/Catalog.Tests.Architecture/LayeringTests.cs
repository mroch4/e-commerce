using Catalog.Domain.Entities;
using FluentAssertions;
using NetArchTest.Rules;

namespace Catalog.Tests.Architecture;

public class LayeringTests
{
    [Fact]
    public void Domain_Should_Not_Reference_Other_Layers()
    {
        var result = Types.InAssembly(typeof(Product).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Catalog.Application",
                "Catalog.Infrastructure",
                "Catalog.Api",
                "Microsoft.EntityFrameworkCore",
                "MediatR")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(Catalog.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Catalog.Infrastructure", "Catalog.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_Api()
    {
        var result = Types.InAssembly(typeof(Catalog.Infrastructure.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Catalog.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    private static string FormatFailures(TestResult result) =>
        result.FailingTypes is null
            ? string.Empty
            : string.Join(", ", result.FailingTypes.Select(t => t.FullName));
}
