namespace Ambev.DeveloperEvaluation.Domain.Events;

public class SaleCancelledEvent : DomainEvent
{
    public string SaleNumber { get; }

    public SaleCancelledEvent(Guid aggregateId, string saleNumber)
    {
        AggregateId = aggregateId;
        SaleNumber = saleNumber;
    }
}
