using DDD.Application.Commands;
using DDD.Domain.Models;
using DDD.Domain.ValueObjects;
using DDD.Infrastructure.EventStore;
using MediatR;

namespace DDD.Application.Handlers;

public class AccountCommandHandler : 
    IRequestHandler<OpenAccountCommand, Guid>,
    IRequestHandler<DepositFundsCommand>,
    IRequestHandler<WithdrawFundsCommand>
{
    private readonly IEventStore _eventStore;

    public AccountCommandHandler(IEventStore eventStore)
    {
        _eventStore = eventStore;
    }

    public async Task<Guid> Handle(OpenAccountCommand request, CancellationToken cancellationToken)
    {
        var accountId = Guid.NewGuid();
        var account = new Account(accountId, request.Owner, new Money(request.InitialBalance, request.Currency));
        
        await _eventStore.SaveEventsAsync(accountId, account.GetUncommittedEvents(), -1);
        return accountId;
    }

    public async Task Handle(DepositFundsCommand request, CancellationToken cancellationToken)
    {
        var events = await _eventStore.GetEventsAsync(request.AccountId);
        var account = new Account();
        account.LoadFromHistory(events);

        account.Deposit(request.Amount);

        await _eventStore.SaveEventsAsync(account.Id, account.GetUncommittedEvents(), account.Version);
    }

    public async Task Handle(WithdrawFundsCommand request, CancellationToken cancellationToken)
    {
        var events = await _eventStore.GetEventsAsync(request.AccountId);
        var account = new Account();
        account.LoadFromHistory(events);

        account.Withdraw(request.Amount);

        await _eventStore.SaveEventsAsync(account.Id, account.GetUncommittedEvents(), account.Version);
    }
}
