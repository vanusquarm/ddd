using DDD.Domain.Events;

namespace DDD.Infrastructure.EventStore;

public interface IEventStore
{
    Task SaveEventsAsync(Guid aggregateId, IEnumerable<IDomainEvent> events, int expectedVersion);
    Task<List<IDomainEvent>> GetEventsAsync(Guid aggregateId);
}

public class ConcurrencyException : Exception
{
    public ConcurrencyException(string message) : base(message) { }
}
