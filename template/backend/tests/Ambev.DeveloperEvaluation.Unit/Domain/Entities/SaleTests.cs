using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using AutoFixture;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the <see cref="Sale"/> entity.
/// </summary>
public class SaleTests
{
    private readonly Fixture _fixture;

    public SaleTests()
    {
        _fixture = new Fixture();
    }

    /// <summary>
    /// Tests that adding an item with quantity between 4 and 9 applies a 10% discount.
    /// </summary>
    [Fact(DisplayName = "AddItem applies 10% discount for 4-9 quantity")]
    public void AddItem_QuantityBetween4And9_Applies10PercentDiscount()
    {
        // Arrange
        var sale = CreateValidSale();
        sale.AddItem(Guid.NewGuid(), "Product", 5, 10m);

        // Assert
        sale.Items.Should().HaveCount(1);
        sale.Items[0].Discount.Should().Be(5m);
        sale.TotalAmount.Should().Be(45m);
    }

    [Fact(DisplayName = "AddItem applies 20% discount for 10-20 quantity")]
    public void AddItem_QuantityBetween10And20_Applies20PercentDiscount()
    {
        // Arrange
        var sale = CreateValidSale();
        sale.AddItem(Guid.NewGuid(), "Product", 10, 10m);

        // Assert
        sale.Items.Should().HaveCount(1);
        sale.Items[0].Discount.Should().Be(20m);
        sale.TotalAmount.Should().Be(80m);
    }

    /// <summary>
    /// Tests that adding an item exceeding 20 quantity throws an exception.
    /// </summary>
    [Fact(DisplayName = "AddItem throws when quantity > 20")]
    public void AddItem_QuantityGreaterThan20_ThrowsInvalidOperationException()
    {
        // Arrange
        var sale = CreateValidSale();

        // Act
        Action act = () => sale.AddItem(Guid.NewGuid(), "Product", 21, 10m);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot sell more than 20 identical items");
    }

    /// <summary>
    /// Tests that updating a sale raises a SaleModifiedEvent.
    /// </summary>
    [Fact(DisplayName = "Update sale raises SaleModifiedEvent")]
    public void Update_ModifyCustomerOrBranch_AddsSaleModifiedEvent()
    {
        // Arrange
        var sale = CreateValidSale();
        sale.AddItem(Guid.NewGuid(), "Product", 4, 10m);

        // Act
        sale.Update("Updated Customer", "Updated Branch");

        // Assert
        sale.DomainEvents.Should().ContainSingle(e => e.GetType().Name == "SaleModifiedEvent");
        sale.CustomerName.Should().Be("Updated Customer");
        sale.BranchName.Should().Be("Updated Branch");
    }

    /// <summary>
    /// Tests that cancelling a sale updates the status and item statuses.
    /// </summary>
    [Fact(DisplayName = "Cancel sale sets status and item statuses")]
    public void Cancel_ChangesStatusAndItemStatus()
    {
        // Arrange
        var sale = CreateValidSale();
        sale.AddItem(Guid.NewGuid(), "Product", 1, 10m);

        // Act
        sale.Cancel();

        // Assert
        sale.Status.Should().Be(SaleStatus.Cancelled);
        sale.Items.Should().AllSatisfy(i => i.Status.Should().Be(ItemStatus.Cancelled));
        sale.DomainEvents.Should().ContainSingle(e => e.GetType().Name == "SaleCancelledEvent");
    }

    private static Sale CreateValidSale()
    {
        return new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            Guid.NewGuid(),
            "Test Customer",
            Guid.NewGuid(),
            "Test Branch");
    }
}
