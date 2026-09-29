using FluentAssertions;
using NetArchTest.Rules;

namespace Payment.Tests.Architecture;

public class LayeringTests
{
    [Fact]
    public void Domain_Should_Not_Reference_Other_Layers()
    {
        var result = Types.InAssembly(typeof(global::Payment.Domain.Entities.Payment).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Payment.Application",
                "Payment.Infrastructure",
                "Payment.Api",
                "MediatR",
                "Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(global::Payment.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Payment.Infrastructure", "Payment.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_Api()
    {
        var result = Types.InAssembly(typeof(global::Payment.Infrastructure.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Payment.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(FormatFailures(result));
    }

    private static string FormatFailures(TestResult result) =>
        result.FailingTypes is null
            ? string.Empty
            : string.Join(", ", result.FailingTypes.Select(t => t.FullName));
}
