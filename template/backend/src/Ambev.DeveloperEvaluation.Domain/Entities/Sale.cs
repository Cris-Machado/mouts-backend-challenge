using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Events;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class Sale : BaseEntity
{
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public SaleStatus Status { get; set; }
    public List<SaleItem> Items { get; set; } = new();
    public List<DomainEvent> DomainEvents { get; set; } = new();

    protected Sale() { }

    public Sale(string saleNumber, Guid customerId, string customerName, Guid branchId, string branchName)
    {
        Id = Guid.NewGuid();
        SaleNumber = saleNumber;
        SaleDate = DateTime.UtcNow;
        CustomerId = customerId;
        CustomerName = customerName;
        BranchId = branchId;
        BranchName = branchName;
        Status = SaleStatus.Active;
        TotalAmount = 0;
    }

    public void AddItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (quantity > 20)
            throw new InvalidOperationException("Cannot sell more than 20 identical items");

        var discount = CalculateDiscount(quantity, unitPrice);
        var item = new SaleItem(productId, productName, quantity, unitPrice, discount);
        item.SaleId = this.Id;
        Items.Add(item);
        RecalculateTotal();
    }

    public void RemoveItem(Guid itemId)
    {
        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            Items.Remove(item);
            RaiseDomainEvent(new ItemCancelledEvent(item.Id, Id));
            RecalculateTotal();
        }
    }

    public void Cancel()
    {
        if (Status == SaleStatus.Cancelled)
            throw new InvalidOperationException("Sale is already cancelled");

        Status = SaleStatus.Cancelled;
        foreach (var item in Items)
        {
            item.Status = ItemStatus.Cancelled;
        }
        RaiseDomainEvent(new SaleCancelledEvent(Id, SaleNumber));
    }

    public void Update(string customerName, string branchName)
    {
        if (Status == SaleStatus.Cancelled)
            throw new InvalidOperationException("Cannot update a cancelled sale");

        var changed = false;

        if (!string.Equals(CustomerName, customerName, StringComparison.OrdinalIgnoreCase))
        {
            CustomerName = customerName;
            changed = true;
        }

        if (!string.Equals(BranchName, branchName, StringComparison.OrdinalIgnoreCase))
        {
            BranchName = branchName;
            changed = true;
        }

        if (changed)
        {
            RaiseDomainEvent(new SaleModifiedEvent(Id, SaleNumber, TotalAmount));
        }
    }

    private decimal CalculateDiscount(int quantity, decimal unitPrice)
    {
        if (quantity < 4)
            return 0;

        if (quantity >= 10 && quantity <= 20)
            return (quantity * unitPrice) * 0.2m;

        if (quantity >= 4)
            return (quantity * unitPrice) * 0.1m;

        return 0;
    }

    private void RecalculateTotal()
    {
        TotalAmount = Items.Sum(i => i.TotalAmount);
    }

    private void RaiseDomainEvent(DomainEvent domainEvent)
    {
        DomainEvents.Add(domainEvent);
    }
}
