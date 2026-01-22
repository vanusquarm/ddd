using DDD.Domain.Events;
using MediatR;

namespace DDD.Infrastructure.Projections;

public class AccountProjectionHandler : 
    INotificationHandler<AccountOpened>,
    INotificationHandler<MoneyDeposited>,
    INotificationHandler<MoneyWithdrawn>
{
    private readonly IAccountReadRepository _repository;

    public AccountProjectionHandler(IAccountReadRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(AccountOpened notification, CancellationToken cancellationToken)
    {
        var model = new AccountReadModel
        {
            Id = notification.AccountId,
            Owner = notification.Owner,
            Balance = notification.InitialBalance,
            Currency = notification.Currency,
            LastUpdated = notification.OccurredOn
        };
        await _repository.UpdateAsync(model);
    }

    public async Task Handle(MoneyDeposited notification, CancellationToken cancellationToken)
    {
        var model = await _repository.GetByIdAsync(notification.AccountId);
        if (model != null)
        {
            model.Balance = notification.NewBalance;
            model.LastUpdated = notification.OccurredOn;
            await _repository.UpdateAsync(model);
        }
    }

    public async Task Handle(MoneyWithdrawn notification, CancellationToken cancellationToken)
    {
        var model = await _repository.GetByIdAsync(notification.AccountId);
        if (model != null)
        {
            model.Balance = notification.NewBalance;
            model.LastUpdated = notification.OccurredOn;
            await _repository.UpdateAsync(model);
        }
    }
}
