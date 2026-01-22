using DDD.Domain.Events;
using DDD.Domain.ValueObjects;

namespace DDD.Domain.Models;

public class Account : AggregateRoot
{
    public string Owner { get; private set; } = string.Empty;
    public Money Balance { get; private set; } = null!;
    public bool IsActive { get; private set; }

    public Account() { } // Required for reconstitution

    public Account(Guid id, string owner, Money initialBalance)
    {
        RaiseEvent(new AccountOpened(id, owner, initialBalance.Currency, initialBalance.Amount));
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new InvalidOperationException("Deposit amount must be positive.");
        
        var newBalance = Balance.Amount + amount;
        RaiseEvent(new MoneyDeposited(Id, amount, newBalance));
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new InvalidOperationException("Withdrawal amount must be positive.");
        if (Balance.Amount - amount < 0) throw new InvalidOperationException("Insufficient funds.");

        var newBalance = Balance.Amount - amount;
        RaiseEvent(new MoneyWithdrawn(Id, amount, newBalance));
    }

    // Event Handlers (State Transitions)
    internal void On(AccountOpened e)
    {
        Id = e.AccountId;
        Owner = e.Owner;
        Balance = new Money(e.InitialBalance, e.Currency);
        IsActive = true;
    }

    internal void On(MoneyDeposited e)
    {
        Balance = Balance with { Amount = e.NewBalance };
    }

    internal void On(MoneyWithdrawn e)
    {
        Balance = Balance with { Amount = e.NewBalance };
    }
}
