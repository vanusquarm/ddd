namespace DDD.Domain.ValueObjects;

public record Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; }

    public Money(decimal amount, string currency)
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative", nameof(amount));
        if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency is required", nameof(currency));
        
        Amount = amount;
        Currency = currency;
    }

    public static Money operator +(Money left, decimal right) => left with { Amount = left.Amount + right };
    public static Money operator -(Money left, decimal right) => left with { Amount = left.Amount - right };

    public override string ToString() => $"{Amount} {Currency}";
}
