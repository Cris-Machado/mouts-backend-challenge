namespace Ambev.DeveloperEvaluation.Domain.Events;

public class SaleModifiedEvent : DomainEvent
{
    public string SaleNumber { get; }
    public decimal TotalAmount { get; }

    public SaleModifiedEvent(Guid aggregateId, string saleNumber, decimal totalAmount)
    {
        AggregateId = aggregateId;
        SaleNumber = saleNumber;
        TotalAmount = totalAmount;
    }
}
