namespace DDD.Domain.Events;

public record AccountOpened(Guid AccountId, string Owner, string Currency, decimal InitialBalance) 
    : DomainEvent(AccountId);

public record MoneyDeposited(Guid AccountId, decimal Amount, decimal NewBalance) 
    : DomainEvent(AccountId);

public record MoneyWithdrawn(Guid AccountId, decimal Amount, decimal NewBalance) 
    : DomainEvent(AccountId);
