using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using AutoFixture;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class GetSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly GetSaleCommandHandler _handler;
    private readonly Fixture _fixture;

    public GetSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<GetSaleProfile>());
        _handler = new GetSaleCommandHandler(_saleRepository, mapperConfig.CreateMapper());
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

    [Fact(DisplayName = "Given sale exists When getting by id Then returns mapped result")]
    public async Task Handle_ExistingSale_ReturnsMappedResult()
    {
        var sale = _fixture.Create<Sale>();
        var command = new GetSaleCommand(sale.Id);

        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>())
            .Returns(sale);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        result.SaleNumber.Should().Be(sale.SaleNumber);
        result.CustomerName.Should().Be(sale.CustomerName);
        result.BranchName.Should().Be(sale.BranchName);
        result.TotalAmount.Should().Be(sale.TotalAmount);
        result.Items.Should().HaveCount(1);
        result.Items[0].ProductName.Should().Be("Product A");

        await _saleRepository.Received(1).GetByIdAsync(sale.Id, Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sale does not exist When getting by id Then throws exception")]
    public async Task Handle_NonExistingSale_ThrowsInvalidOperationException()
    {
        var saleId = _fixture.Create<Guid>();
        var command = new GetSaleCommand(saleId);

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>())
            .Returns((Sale?)null);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Sale with ID {saleId} not found");
    }
}
