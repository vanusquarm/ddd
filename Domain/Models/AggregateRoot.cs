using DDD.Domain.Events;

namespace DDD.Domain.Models;

public abstract class AggregateRoot
{
    public Guid Id { get; protected set; }
    public int Version { get; private set; } = -1;

    private readonly List<IDomainEvent> _uncommittedEvents = new();

    public IEnumerable<IDomainEvent> GetUncommittedEvents() => _uncommittedEvents.AsReadOnly();

    public void ClearUncommittedEvents() => _uncommittedEvents.Clear();

    protected void RaiseEvent(IDomainEvent @event)
    {
        ApplyEvent(@event, true);
    }

    public void LoadFromHistory(IEnumerable<IDomainEvent> history)
    {
        foreach (var @event in history)
        {
            ApplyEvent(@event, false);
        }
    }

    private void ApplyEvent(IDomainEvent @event, bool isNew)
    {
        // Dynamic dispatch to the 'On' methods
        ((dynamic)this).On((dynamic)@event);

        if (isNew)
        {
            _uncommittedEvents.Add(@event);
        }
        else
        {
            Id = @event.AggregateId;
            Version = @event.Version;
        }
    }
}
