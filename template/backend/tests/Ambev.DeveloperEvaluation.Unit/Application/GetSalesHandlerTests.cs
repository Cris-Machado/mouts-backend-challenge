using Ambev.DeveloperEvaluation.Application.Sales.GetSales;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using AutoFixture;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class GetSalesHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly GetSalesQueryHandler _handler;
    private readonly Fixture _fixture;

    public GetSalesHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<GetSaleProfile>());
        _handler = new GetSalesQueryHandler(_saleRepository, mapperConfig.CreateMapper());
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

    [Fact(DisplayName = "Given no sales When listing Then returns empty list")]
    public async Task Handle_WithoutSales_ReturnsEmptyList()
    {
        _saleRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(new List<Sale>());

        var result = await _handler.Handle(new GetSalesQuery(), CancellationToken.None);

        result.Sales.Should().NotBeNull();
        result.Sales.Should().BeEmpty();

        await _saleRepository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given sales exist When listing Then returns mapped sales")]
    public async Task Handle_WithSales_ReturnsMappedSales()
    {
        var sales = _fixture.CreateMany<Sale>(2).ToList();

        _saleRepository.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns(sales);

        var result = await _handler.Handle(new GetSalesQuery(), CancellationToken.None);

        result.Sales.Should().HaveCount(2);
        result.Sales.Should().OnlyContain(s => !string.IsNullOrWhiteSpace(s.SaleNumber));
        result.Sales.Should().OnlyContain(s => s.Items.Count == 1);

        await _saleRepository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
    }
}
