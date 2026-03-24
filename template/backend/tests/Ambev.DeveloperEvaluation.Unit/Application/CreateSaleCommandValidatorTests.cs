using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using AutoFixture;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class CreateSaleCommandValidatorTests
{
    private readonly CreateSaleCommandValidator _validator;
    private readonly Fixture _fixture;

    public CreateSaleCommandValidatorTests()
    {
        _validator = new CreateSaleCommandValidator();
        _fixture = new Fixture();

        _fixture.Customize<CreateSaleCommand>(c => c
            .With(x => x.CustomerId, Guid.NewGuid())
            .With(x => x.CustomerName, "Customer")
            .With(x => x.BranchId, Guid.NewGuid())
            .With(x => x.BranchName, "Branch")
            .With(x => x.Items, new List<SaleItemCommand>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product",
                    Quantity = 2,
                    UnitPrice = 10m
                }
            }));
    }

    [Fact(DisplayName = "Given valid command When validating Then should not have errors")]
    public void Given_ValidCommand_When_Validated_Then_ShouldNotHaveErrors()
    {
        var command = _fixture.Create<CreateSaleCommand>();

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact(DisplayName = "Given empty customer id When validating Then should have error")]
    public void Given_EmptyCustomerId_When_Validated_Then_ShouldHaveError()
    {
        var command = _fixture.Create<CreateSaleCommand>();
        command.CustomerId = Guid.Empty;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.CustomerId);
    }

    [Fact(DisplayName = "Given empty items When validating Then should have error")]
    public void Given_EmptyItems_When_Validated_Then_ShouldHaveError()
    {
        var command = _fixture.Create<CreateSaleCommand>();
        command.Items = new List<SaleItemCommand>();

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact(DisplayName = "Given invalid item quantity When validating Then should have error")]
    public void Given_InvalidItemQuantity_When_Validated_Then_ShouldHaveError()
    {
        var command = _fixture.Create<CreateSaleCommand>();
        command.Items[0].Quantity = 21;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor("Items[0].Quantity");
    }

    [Fact(DisplayName = "Given item with zero quantity When validating Then should have error")]
    public void Given_ItemWithZeroQuantity_When_Validated_Then_ShouldHaveError()
    {
        var command = _fixture.Create<CreateSaleCommand>();
        command.Items[0].Quantity = 0;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor("Items[0].Quantity");
    }

    [Fact(DisplayName = "Given item with empty product id When validating Then should have error")]
    public void Given_ItemWithEmptyProductId_When_Validated_Then_ShouldHaveError()
    {
        var command = _fixture.Create<CreateSaleCommand>();
        command.Items[0].ProductId = Guid.Empty;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor("Items[0].ProductId");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Given_ItemWithNonPositiveUnitPrice_When_Validated_Then_ShouldHaveError(decimal price)
    {
        var command = _fixture.Create<CreateSaleCommand>();
        command.Items[0].UnitPrice = price;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor("Items[0].UnitPrice");
    }
}
