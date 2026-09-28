using FluentAssertions;
using NetArchTest.Rules;

namespace Order.Tests.Architecture;

public class LayeringTests
{
    [Fact]
    public void Domain_Should_Not_Reference_Other_Layers()
    {
        var result = Types.InAssembly(typeof(global::Order.Domain.Entities.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Order.Application",
                "Order.Infrastructure",
                "Order.Api",
                "MediatR",
                "Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(global::Order.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Order.Infrastructure", "Order.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_Api()
    {
        var result = Types.InAssembly(typeof(global::Order.Infrastructure.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Order.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    private static string FormatFailures(TestResult result) =>
        result.FailingTypes is null
            ? string.Empty
            : string.Join(", ", result.FailingTypes.Select(t => t.FullName));
}
