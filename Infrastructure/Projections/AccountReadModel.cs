namespace DDD.Infrastructure.Projections;

public class AccountReadModel
{
    public Guid Id { get; set; }
    public string Owner { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; }
}

public interface IAccountReadRepository
{
    Task UpdateAsync(AccountReadModel model);
    Task<AccountReadModel?> GetByIdAsync(Guid id);
}

public class InMemoryAccountReadRepository : IAccountReadRepository
{
    private readonly ConcurrentDictionary<Guid, AccountReadModel> _cache = new();

    public Task UpdateAsync(AccountReadModel model)
    {
        _cache[model.Id] = model;
        return Task.CompletedTask;
    }

    public Task<AccountReadModel?> GetByIdAsync(Guid id)
    {
        _cache.TryGetValue(id, out var model);
        return Task.FromResult(model);
    }
}
