using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Factory for creating test data for Sale entities.
/// </summary>
public class SaleTestData
{
    /// <summary>
    /// Creates a valid sale with default test data.
    /// </summary>
    public static Sale GenerateValidSale(
        string saleNumber = "S-TEST-001",
        string customerName = "Test Customer",
        string branchName = "Test Branch")
    {
        return new Sale(
            saleNumber,
            Guid.NewGuid(),
            customerName,
            Guid.NewGuid(),
            branchName);
    }

    /// <summary>
    /// Creates a sale with a single item for testing quantity-based discounts.
    /// </summary>
    public static Sale GenerateSaleWithItemQuantity(int quantity, decimal unitPrice = 10m)
    {
        var sale = GenerateValidSale();
        sale.AddItem(Guid.NewGuid(), "Test Product", quantity, unitPrice);
        return sale;
    }

    /// <summary>
    /// Creates a sale with multiple items for testing aggregation.
    /// </summary>
    public static Sale GenerateSaleWithMultipleItems()
    {
        var sale = GenerateValidSale();
        sale.AddItem(Guid.NewGuid(), "Product A", 5, 10m);
        sale.AddItem(Guid.NewGuid(), "Product B", 15, 20m);
        return sale;
    }

    /// <summary>
    /// Creates a cancelled sale.
    /// </summary>
    public static Sale GenerateCancelledSale()
    {
        var sale = GenerateValidSale();
        sale.AddItem(Guid.NewGuid(), "Test Product", 1, 10m);
        sale.Cancel();
        return sale;
    }
}
