using FluentAssertions;
using Payment.Domain.Entities;
using Payment.Domain.Events;
using Payment.Domain.Exceptions;
using Payment.Domain.ValueObjects;

namespace Payment.Tests.Unit.Domain;

public class PaymentTests
{
    private static Payment.Domain.Entities.Payment CreatePendingPayment(decimal amount = 10m, string currency = "USD") =>
        Payment.Domain.Entities.Payment.Initiate(
            new OrderId(Guid.NewGuid()),
            new Money(amount, currency),
            new IdempotencyKey(Guid.NewGuid().ToString()));

    [Fact]
    public void Initiate_WithPositiveAmount_SetsExpectedPropertiesAndRaisesPaymentInitiated()
    {
        var orderId = new OrderId(Guid.NewGuid());
        var amount = new Money(10m, "USD");
        var idempotencyKey = new IdempotencyKey("key-1");

        var payment = Payment.Domain.Entities.Payment.Initiate(orderId, amount, idempotencyKey);

        payment.OrderId.Should().Be(orderId);
        payment.Amount.Should().Be(amount);
        payment.IdempotencyKey.Should().Be(idempotencyKey);
        payment.Status.Should().Be(PaymentStatus.Pending);
        payment.DomainEvents.Should().ContainSingle(e => e is PaymentInitiated);
    }

    [Fact]
    public void Initiate_WithNonPositiveAmount_Throws()
    {
        var act = () => Payment.Domain.Entities.Payment.Initiate(
            new OrderId(Guid.NewGuid()), new Money(0m, "USD"), new IdempotencyKey("key"));

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Authorize_FromPending_TransitionsToAuthorizedAndRaisesEvent()
    {
        var payment = CreatePendingPayment();

        payment.Authorize("gw-ref-1");

        payment.Status.Should().Be(PaymentStatus.Authorized);
        payment.GatewayReference.Should().Be("gw-ref-1");
        payment.DomainEvents.Should().Contain(e => e is PaymentAuthorized);
    }

    [Fact]
    public void Authorize_FromNonPending_Throws()
    {
        var payment = CreatePendingPayment();
        payment.Authorize("gw-ref-1");

        var act = () => payment.Authorize("gw-ref-2");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Capture_FromAuthorized_TransitionsToCapturedAndRaisesEvent()
    {
        var payment = CreatePendingPayment();
        payment.Authorize("gw-ref-1");

        payment.Capture();

        payment.Status.Should().Be(PaymentStatus.Captured);
        payment.DomainEvents.Should().Contain(e => e is PaymentCaptured);
    }

    [Fact]
    public void Capture_FromPending_Throws()
    {
        var payment = CreatePendingPayment();

        var act = payment.Capture;

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Fail_FromPending_TransitionsToFailedAndRaisesEvent()
    {
        var payment = CreatePendingPayment();

        payment.Fail("Gateway declined.");

        payment.Status.Should().Be(PaymentStatus.Failed);
        payment.FailureReason.Should().Be("Gateway declined.");
        payment.DomainEvents.Should().Contain(e => e is PaymentFailed);
    }

    [Fact]
    public void Fail_FromCaptured_Throws()
    {
        var payment = CreatePendingPayment();
        payment.Authorize("gw-ref-1");
        payment.Capture();

        var act = () => payment.Fail("too late");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Refund_FromCaptured_TransitionsToRefundedAndRaisesEvent()
    {
        var payment = CreatePendingPayment();
        payment.Authorize("gw-ref-1");
        payment.Capture();

        payment.Refund();

        payment.Status.Should().Be(PaymentStatus.Refunded);
        payment.DomainEvents.Should().Contain(e => e is PaymentRefunded);
    }

    [Fact]
    public void Refund_FromPending_Throws()
    {
        var payment = CreatePendingPayment();

        var act = payment.Refund;

        act.Should().Throw<DomainException>();
    }
}
