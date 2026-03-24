using Ambev.DeveloperEvaluation.Application.Sales.CancelSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoFixture;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class CancelSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly CancelSaleCommandHandler _handler;
    private readonly Fixture _fixture;

    public CancelSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _handler = new CancelSaleCommandHandler(_saleRepository);
        _fixture = new Fixture();

        _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
            .ForEach(b => _fixture.Behaviors.Remove(b));
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());

        _fixture.Customize<Sale>(c => c
            .FromFactory(() =>
            {
                var sale = new Sale(
                    $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
                    Guid.NewGuid(),
                    "Test Customer",
                    Guid.NewGuid(),
                    "Test Branch");

                sale.AddItem(Guid.NewGuid(), "Product A", 5, 10m);
                return sale;
            })
            .OmitAutoProperties());
    }

    [Fact(DisplayName = "Given sale exists When cancelling Then returns cancelled result")]
    public async Task Handle_ExistingSale_CancelsSaleAndReturnsResult()
    {
        // Given
        var sale = _fixture.Create<Sale>();
        var command = new CancelSaleCommand(sale.Id);

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
            .Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Sale>());

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Id.Should().Be(sale.Id);
        result.SaleNumber.Should().Be(sale.SaleNumber);
        result.Status.Should().Be(SaleStatus.Cancelled.ToString());
        sale.Status.Should().Be(SaleStatus.Cancelled);
        sale.Items.Should().OnlyContain(i => i.Status == ItemStatus.Cancelled);

        await _saleRepository.Received(1).GetByIdAsync(sale.Id, Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale does not exist When cancelling Then throws exception")]
    public async Task Handle_NonExistingSale_ThrowsInvalidOperationException()
    {
        // Given
        var saleId = _fixture.Create<Guid>();
        var command = new CancelSaleCommand(saleId);

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>())
            .Returns((Sale?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Sale with ID {saleId} not found");

        await _saleRepository.DidNotReceive().UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given already cancelled sale When cancelling again Then throws exception")]
    public async Task Handle_AlreadyCancelledSale_ThrowsInvalidOperationException()
    {
        // Given
        var sale = _fixture.Create<Sale>();
        sale.Cancel();  // First cancellation

        var command = new CancelSaleCommand(sale.Id);

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
            .Returns(sale);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Sale is already cancelled");

        await _saleRepository.DidNotReceive().UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale with multiple items When cancelling Then all items are marked as cancelled")]
    public async Task Handle_SaleWithMultipleItems_AllItemsMarkedAsCancelled()
    {
        // Given
        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            Guid.NewGuid(),
            "Test Customer",
            Guid.NewGuid(),
            "Test Branch");

        sale.AddItem(Guid.NewGuid(), "Item 1", 5, 100m);
        sale.AddItem(Guid.NewGuid(), "Item 2", 10, 50m);
        sale.AddItem(Guid.NewGuid(), "Item 3", 3, 75m);

        var itemCountBeforeCancel = sale.Items.Count;

        var command = new CancelSaleCommand(sale.Id);

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
            .Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Sale>());

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Status.Should().Be(SaleStatus.Cancelled.ToString());
        sale.Items.Count.Should().Be(itemCountBeforeCancel);
        sale.Items.Should().AllSatisfy(item =>
            item.Status.Should().Be(ItemStatus.Cancelled));
    }

    [Fact(DisplayName = "Given active sale with discount items When cancelling Then all discounted items marked as cancelled")]
    public async Task Handle_SaleWithDiscountedItems_AllMarkedAsCancelled()
    {
        // Given
        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            Guid.NewGuid(),
            "Test Customer",
            Guid.NewGuid(),
            "Test Branch");

        // Add items with different discount tiers
        sale.AddItem(Guid.NewGuid(), "NoDiscountItem", 3, 100m);      // No discount
        sale.AddItem(Guid.NewGuid(), "Tier1DiscountItem", 5, 100m);   // 10% discount
        sale.AddItem(Guid.NewGuid(), "Tier2DiscountItem", 15, 100m);  // 20% discount

        var command = new CancelSaleCommand(sale.Id);

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
            .Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Sale>());

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        sale.Status.Should().Be(SaleStatus.Cancelled);
        sale.Items.Should().HaveCount(3);
        sale.Items.Should().AllSatisfy(item =>
            item.Status.Should().Be(ItemStatus.Cancelled));
    }

    [Fact(DisplayName = "Given sale with single item When cancelling Then item is marked as cancelled")]
    public async Task Handle_SaleWithSingleItem_ItemMarkedAsCancelled()
    {
        // Given
        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            Guid.NewGuid(),
            "Test Customer",
            Guid.NewGuid(),
            "Test Branch");

        sale.AddItem(Guid.NewGuid(), "Single Item", 5, 100m);

        var command = new CancelSaleCommand(sale.Id);

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
            .Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Sale>());

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Status.Should().Be(SaleStatus.Cancelled.ToString());
        sale.Items.Should().HaveCount(1);
        sale.Items.First().Status.Should().Be(ItemStatus.Cancelled);
    }
}
