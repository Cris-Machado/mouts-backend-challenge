namespace Ambev.DeveloperEvaluation.Domain.Events;

public class SaleCreatedEvent : DomainEvent
{
    public string SaleNumber { get; }
    public Guid CustomerId { get; }
    public decimal TotalAmount { get; }

    public SaleCreatedEvent(Guid aggregateId, string saleNumber, Guid customerId, decimal totalAmount)
    {
        AggregateId = aggregateId;
        SaleNumber = saleNumber;
        CustomerId = customerId;
        TotalAmount = totalAmount;
    }
}
