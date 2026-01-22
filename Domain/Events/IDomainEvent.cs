using MediatR;

namespace DDD.Domain.Events;

public interface IDomainEvent : INotification
{
    Guid AggregateId { get; }
    DateTime OccurredOn { get; }
    int Version { get; set; }
}

public abstract record DomainEvent(Guid AggregateId, int Version = 0) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public int Version { get; set; } = Version;
}
