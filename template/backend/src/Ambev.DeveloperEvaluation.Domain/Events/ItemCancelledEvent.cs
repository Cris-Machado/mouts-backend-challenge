namespace Ambev.DeveloperEvaluation.Domain.Events;

public class ItemCancelledEvent : DomainEvent
{
    public Guid ItemId { get; }

    public ItemCancelledEvent(Guid itemId, Guid aggregateId)
    {
        ItemId = itemId;
        AggregateId = aggregateId;
    }
}
