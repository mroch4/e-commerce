using Payment.Domain.Exceptions;

namespace Payment.Domain.ValueObjects;

public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new DomainException("Cannot combine money in different currencies.");

        return a with { Amount = a.Amount + b.Amount };
    }

    public override string ToString() => $"{Amount} {Currency}";
}
