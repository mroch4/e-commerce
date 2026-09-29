using FluentAssertions;
using Payment.Application.Payments.Commands.InitiatePayment;

namespace Payment.Tests.Unit.Application;

public class InitiatePaymentValidatorTests
{
    [Fact]
    public void WithValidCommand_HasNoErrors()
    {
        var validator = new InitiatePaymentValidator();
        var command = new InitiatePaymentCommand(Guid.NewGuid(), 10m, "USD", "idempotency-key-1");

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void WithEmptyOrderId_HasError()
    {
        var validator = new InitiatePaymentValidator();
        var command = new InitiatePaymentCommand(Guid.Empty, 10m, "USD", "idempotency-key-1");

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void WithNonPositiveAmount_HasError()
    {
        var validator = new InitiatePaymentValidator();
        var command = new InitiatePaymentCommand(Guid.NewGuid(), 0m, "USD", "idempotency-key-1");

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void WithEmptyIdempotencyKey_HasError()
    {
        var validator = new InitiatePaymentValidator();
        var command = new InitiatePaymentCommand(Guid.NewGuid(), 10m, "USD", string.Empty);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
