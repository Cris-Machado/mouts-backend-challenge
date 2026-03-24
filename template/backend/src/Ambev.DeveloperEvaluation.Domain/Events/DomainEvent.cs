namespace Ambev.DeveloperEvaluation.Domain.Events;

public abstract class DomainEvent
{
    public DateTime OccurredAt { get; protected set; } = DateTime.UtcNow;
    public Guid AggregateId { get; protected set; }
}
