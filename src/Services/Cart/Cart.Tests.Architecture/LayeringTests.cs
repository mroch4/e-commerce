using FluentAssertions;
using NetArchTest.Rules;
using CartAggregate = Cart.Domain.Entities.Cart;

namespace Cart.Tests.Architecture;

public class LayeringTests
{
    [Fact]
    public void Domain_Should_Not_Reference_Other_Layers()
    {
        var result = Types.InAssembly(typeof(CartAggregate).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Cart.Application",
                "Cart.Infrastructure",
                "Cart.Api",
                "Microsoft.EntityFrameworkCore",
                "MediatR")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(Cart.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Cart.Infrastructure", "Cart.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_Api()
    {
        var result = Types.InAssembly(typeof(Cart.Infrastructure.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Cart.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    private static string FormatFailures(TestResult result) =>
        result.FailingTypes is null
            ? string.Empty
            : string.Join(", ", result.FailingTypes.Select(t => t.FullName));
}
