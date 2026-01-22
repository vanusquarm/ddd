using System.Collections.Concurrent;
using DDD.Domain.Events;
using MediatR;

namespace DDD.Infrastructure.EventStore;

public class InMemoryEventStore : IEventStore
{
    private readonly ConcurrentDictionary<Guid, List<IDomainEvent>> _streams = new();
    private readonly IMediator _mediator;

    public InMemoryEventStore(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task SaveEventsAsync(Guid aggregateId, IEnumerable<IDomainEvent> events, int expectedVersion)
    {
        if (!_streams.ContainsKey(aggregateId))
        {
            _streams[aggregateId] = new List<IDomainEvent>();
        }

        var stream = _streams[aggregateId];

        // Optimistic Concurrency Check
        if (expectedVersion != -1 && stream[^1].Version != expectedVersion)
        {
            throw new ConcurrencyException("Concurrency conflict: The aggregate was modified by another process.");
        }

        var version = expectedVersion;

        foreach (var @event in events)
        {
            version++;
            @event.Version = version;
            stream.Add(@event);
            
            // Publish to Projections (CQRS)
            await _mediator.Publish(@event);
        }
    }

    public Task<List<IDomainEvent>> GetEventsAsync(Guid aggregateId)
    {
        if (!_streams.TryGetValue(aggregateId, out var stream))
        {
            throw new KeyNotFoundException($"Aggregate {aggregateId} not found.");
        }

        return Task.FromResult(stream.ToList());
    }
}
