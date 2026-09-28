using FluentAssertions;
using Inventory.Domain.Entities;
using NetArchTest.Rules;

namespace Inventory.Tests.Architecture;

public class LayeringTests
{
    [Fact]
    public void Domain_Should_Not_Reference_Other_Layers()
    {
        var result = Types.InAssembly(typeof(InventoryItem).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Inventory.Application",
                "Inventory.Infrastructure",
                "Inventory.Api",
                "Dapper",
                "MediatR")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(Inventory.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Inventory.Infrastructure", "Inventory.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_Api()
    {
        var result = Types.InAssembly(typeof(Inventory.Infrastructure.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Inventory.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    private static string FormatFailures(TestResult result) =>
        result.FailingTypes is null
            ? string.Empty
            : string.Join(", ", result.FailingTypes.Select(t => t.FullName));
}
