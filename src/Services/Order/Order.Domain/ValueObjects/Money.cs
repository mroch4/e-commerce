using Order.Domain.Exceptions;

namespace Order.Domain.ValueObjects;

public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new DomainException("Cannot combine money in different currencies.");

        return a with { Amount = a.Amount + b.Amount };
    }

    public static Money operator *(Money money, int quantity) => money with { Amount = money.Amount * quantity };

    public override string ToString() => $"{Amount} {Currency}";
}
