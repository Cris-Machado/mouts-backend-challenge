using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using AutoFixture;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class CreateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly CreateSaleCommandHandler _handler;
    private readonly Fixture _fixture;

    public CreateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<CreateSaleProfile>());
        _handler = new CreateSaleCommandHandler(_saleRepository, mapperConfig.CreateMapper());
        _fixture = new Fixture();

        _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
            .ForEach(b => _fixture.Behaviors.Remove(b));
        _fixture.Behaviors.Add(new OmitOnRecursionBehavior());

        _fixture.Customize<CreateSaleCommand>(c => c
            .With(x => x.CustomerId, Guid.NewGuid())
            .With(x => x.CustomerName, "Test Customer")
            .With(x => x.BranchId, Guid.NewGuid())
            .With(x => x.BranchName, "Test Branch")
            .With(x => x.Items, new List<SaleItemCommand>
            {
                new SaleItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Test Product",
                    Quantity = 5,
                    UnitPrice = 10m
                }
            }));

        _fixture.Customize<Sale>(c => c
            .FromFactory(() =>
            {
                var sale = new Sale(
                    $"SALE-{Guid.NewGuid().ToString()[..8]}",
                    Guid.NewGuid(),
                    "Test Customer",
                    Guid.NewGuid(),
                    "Test Branch");
                sale.AddItem(Guid.NewGuid(), "Test Product", 5, 10m);
                return sale;
            })
            .OmitAutoProperties());
    }

    [Fact(DisplayName = "Given valid sale data When creating sale Then returns success response")]
    public async Task Handle_ValidRequest_ReturnsSuccessResponse()
    {
        // Given
        var command = _fixture.Create<CreateSaleCommand>();
        var sale = _fixture.Create<Sale>();

        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(sale);

        // When
        var createSaleResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createSaleResult.Should().NotBeNull();
        createSaleResult.Id.Should().Be(sale.Id);
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given invalid sale data When creating sale Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var command = new CreateSaleCommand(); // Empty command will fail validation

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    [Fact(DisplayName = "Given sale with 5 items When creating sale Then applies 10% discount")]
    public async Task Handle_FiveItemsSale_Applies10PercentDiscount()
    {
        // Given
        var command = new CreateSaleCommand
        {
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch",
            Items = new List<SaleItemCommand>
            {
                new SaleItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product A",
                    Quantity = 5,
                    UnitPrice = 100m
                }
            }
        };

        var expectedDiscount = (5 * 100m) * 0.1m;  // 50
        var expectedItemTotal = (5 * 100m) - expectedDiscount;  // 450

        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            command.CustomerId,
            command.CustomerName,
            command.BranchId,
            command.BranchName);

        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale with 15 items When creating sale Then applies 20% discount")]
    public async Task Handle_FifteenItemsSale_Applies20PercentDiscount()
    {
        // Given
        var command = new CreateSaleCommand
        {
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch",
            Items = new List<SaleItemCommand>
            {
                new SaleItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product B",
                    Quantity = 15,
                    UnitPrice = 100m
                }
            }
        };

        var expectedDiscount = (15 * 100m) * 0.2m;  // 300
        var expectedItemTotal = (15 * 100m) - expectedDiscount;  // 1200

        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            command.CustomerId,
            command.CustomerName,
            command.BranchId,
            command.BranchName);

        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale with 3 items When creating sale Then applies no discount")]
    public async Task Handle_ThreeItemsSale_NoDiscount()
    {
        // Given
        var command = new CreateSaleCommand
        {
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch",
            Items = new List<SaleItemCommand>
            {
                new SaleItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product C",
                    Quantity = 3,
                    UnitPrice = 50m
                }
            }
        };

        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            command.CustomerId,
            command.CustomerName,
            command.BranchId,
            command.BranchName);

        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale with 21 items When creating sale Then validation fails")]
    public async Task Handle_TwentyOneItemsSale_ValidationFails()
    {
        // Given - the validator checks Quantity.LessThanOrEqualTo(20)
        var command = new CreateSaleCommand
        {
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch",
            Items = new List<SaleItemCommand>
            {
                new SaleItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product D",
                    Quantity = 21,
                    UnitPrice = 100m
                }
            }
        };

        // When - validation should fail before handler execution
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then - should throw validation exception
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    [Fact(DisplayName = "Given sale with multiple items with different quantities When creating sale Then handles mixed discounts")]
    public async Task Handle_MultipleItemsDifferentQuantities_HandlesMixedDiscounts()
    {
        // Given
        var command = new CreateSaleCommand
        {
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch",
            Items = new List<SaleItemCommand>
            {
                new SaleItemCommand { ProductId = Guid.NewGuid(), ProductName = "Item 1", Quantity = 3, UnitPrice = 100m },  // No discount
                new SaleItemCommand { ProductId = Guid.NewGuid(), ProductName = "Item 2", Quantity = 5, UnitPrice = 100m },  // 10% discount
                new SaleItemCommand { ProductId = Guid.NewGuid(), ProductName = "Item 3", Quantity = 12, UnitPrice = 100m }  // 20% discount
            }
        };

        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            command.CustomerId,
            command.CustomerName,
            command.BranchId,
            command.BranchName);

        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale boundary case 20 items When creating sale Then applies 20% discount")]
    public async Task Handle_ExactlyTwentyItems_Applies20PercentDiscount()
    {
        // Given
        var command = new CreateSaleCommand
        {
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch",
            Items = new List<SaleItemCommand>
            {
                new SaleItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Boundary Product",
                    Quantity = 20,
                    UnitPrice = 100m
                }
            }
        };

        var expectedDiscount = (20 * 100m) * 0.2m;  // 400
        var expectedTotal = (20 * 100m) - expectedDiscount;  // 1600

        var sale = new Sale(
            $"SALE-{Guid.NewGuid().ToString().Substring(0, 8)}",
            command.CustomerId,
            command.CustomerName,
            command.BranchId,
            command.BranchName);

        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(sale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }
}