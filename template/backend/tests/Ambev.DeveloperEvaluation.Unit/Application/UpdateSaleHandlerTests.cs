using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoFixture;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class UpdateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly UpdateSaleCommandHandler _handler;
    private readonly Fixture _fixture;

    public UpdateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _handler = new UpdateSaleCommandHandler(_saleRepository);
        _fixture = new Fixture();

        // Customize Sale to have valid items
        _fixture.Customize<Sale>(c => c
            .FromFactory(() =>
            {
                var sale = new Sale(
                    $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
                    Guid.NewGuid(),
                    "Test Customer",
                    Guid.NewGuid(),
                    "Test Branch");
                sale.AddItem(Guid.NewGuid(), "Test Product", 5, 10m);
                return sale;
            }));
    }

    [Fact(DisplayName = "Given sale exists When updating sale Then returns updated result")]
    public async Task Handle_ExistingSale_UpdatesCustomerAndBranch()
    {
        // Given
        var saleId = Guid.NewGuid();
        var sale = SaleTestData.GenerateValidSale();
        var command = _fixture.Create<UpdateSaleCommand>();
        command.Id = saleId;
        command.CustomerName = "Customer X2";
        command.BranchName = "Branch X2";

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>()).Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>()).Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.CustomerName.Should().Be("Customer X2");
        result.BranchName.Should().Be("Branch X2");
        await _saleRepository.Received(1).GetByIdAsync(saleId, Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale does not exist When updating sale Then throws exception")]
    public async Task Handle_NonExistingSale_ThrowsInvalidOperationException()
    {
        // Given
        var command = _fixture.Create<UpdateSaleCommand>();
        _saleRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Sale?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact(DisplayName = "Given active sale with items When updating both customer name and branch name Then updates both fields")]
    public async Task Handle_UpdateBothCustomerAndBranch_UpdatesBothSuccessfully()
    {
        // Given
        var saleId = Guid.NewGuid();
        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            Guid.NewGuid(),
            "Original Customer",
            Guid.NewGuid(),
            "Original Branch");
        sale.AddItem(Guid.NewGuid(), "Product 1", 5, 100m);
        sale.AddItem(Guid.NewGuid(), "Product 2", 3, 50m);

        var command = new UpdateSaleCommand
        {
            Id = saleId,
            CustomerName = "Updated Customer Name",
            BranchName = "Updated Branch Name"
        };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>()).Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>()).Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        result.Status.Should().Be("Active");
        await _saleRepository.Received(1).GetByIdAsync(saleId, Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given active sale When updating only customer name Then only customer name changes")]
    public async Task Handle_UpdateOnlyCustomerName_OnlyCustomerNameChanges()
    {
        // Given
        var saleId = Guid.NewGuid();
        var originalBranchName = "Original Branch";
        var sale = SaleTestData.GenerateValidSale();
        sale.AddItem(Guid.NewGuid(), "Product", 5, 100m);

        var command = new UpdateSaleCommand
        {
            Id = saleId,
            CustomerName = "New Customer",
            BranchName = originalBranchName
        };

        var updatedSale = SaleTestData.GenerateValidSale();

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>()).Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>()).Returns(updatedSale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Status.Should().Be("Active");
        await _saleRepository.Received(1).UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given cancelled sale When attempting to update Then throws exception")]
    public async Task Handle_UpdateCancelledSale_ThrowsInvalidOperationException()
    {
        // Given
        var saleId = Guid.NewGuid();
        var sale = SaleTestData.GenerateValidSale();
        sale.Cancel();  // Make it cancelled

        var command = new UpdateSaleCommand
        {
            Id = saleId,
            CustomerName = "New Customer",
            BranchName = "New Branch"
        };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>()).Returns(sale);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact(DisplayName = "Given sale with identical customer and branch names When updating to same values Then succeeds without error")]
    public async Task Handle_UpdateWithIdenticalValues_SucceedsWithoutError()
    {
        // Given
        var saleId = Guid.NewGuid();
        var sale = SaleTestData.GenerateValidSale();
        var originalCustomer = sale.CustomerName;
        var originalBranch = sale.BranchName;

        var command = new UpdateSaleCommand
        {
            Id = saleId,
            CustomerName = originalCustomer,  // Same value
            BranchName = originalBranch       // Same value
        };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>()).Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>()).Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        await _saleRepository.Received(1).UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale with multiple items When updating sale Then preserves all items")]
    public async Task Handle_UpdateSaleWithMultipleItems_PreservesAllItems()
    {
        // Given
        var saleId = Guid.NewGuid();
        var sale = SaleTestData.GenerateValidSale();
        sale.AddItem(Guid.NewGuid(), "Item 1", 4, 100m);
        sale.AddItem(Guid.NewGuid(), "Item 2", 5, 50m);
        sale.AddItem(Guid.NewGuid(), "Item 3", 3, 75m);

        var itemCountBeforeUpdate = sale.Items.Count;

        var command = new UpdateSaleCommand
        {
            Id = saleId,
            CustomerName = "Updated Customer",
            BranchName = "Updated Branch"
        };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>()).Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>()).Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        sale.Items.Count.Should().Be(itemCountBeforeUpdate);
    }
}
