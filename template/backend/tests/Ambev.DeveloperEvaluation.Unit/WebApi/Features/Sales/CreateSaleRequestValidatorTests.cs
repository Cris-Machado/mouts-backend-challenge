using Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;
using AutoFixture;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.WebApi.Features.Sales;

/// <summary>
/// Tests for CreateSaleRequestValidator to ensure request validation rules are correctly applied.
/// </summary>
public class CreateSaleRequestValidatorTests
{
    private readonly CreateSaleRequestValidator _validator;
    private readonly Fixture _fixture;

    public CreateSaleRequestValidatorTests()
    {
        _validator = new CreateSaleRequestValidator();
        _fixture = new Fixture();

        _fixture.Customize<CreateSaleRequest>(c => c
            .With(x => x.CustomerId, Guid.NewGuid())
            .With(x => x.CustomerName, "Customer Name")
            .With(x => x.BranchId, Guid.NewGuid())
            .With(x => x.BranchName, "Branch Name")
            .With(x => x.Items, new List<SaleItemRequest>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product",
                    Quantity = 5,
                    UnitPrice = 100m
                }
            }));

        _fixture.Customize<SaleItemRequest>(c => c
            .With(x => x.ProductId, Guid.NewGuid())
            .With(x => x.ProductName, "Product Name")
            .With(x => x.Quantity, 5)
            .With(x => x.UnitPrice, 100m));
    }

    [Fact(DisplayName = "Given valid request When validating Then should not have errors")]
    public void Given_ValidRequest_When_Validated_Then_ShouldNotHaveErrors()
    {
        var request = _fixture.Create<CreateSaleRequest>();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact(DisplayName = "Given empty customer id When validating Then should have error")]
    public void Given_EmptyCustomerId_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.CustomerId = Guid.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.CustomerId);
    }

    [Fact(DisplayName = "Given empty customer name When validating Then should have error")]
    public void Given_EmptyCustomerName_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.CustomerName = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.CustomerName);
    }

    [Fact(DisplayName = "Given empty branch id When validating Then should have error")]
    public void Given_EmptyBranchId_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.BranchId = Guid.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.BranchId);
    }

    [Fact(DisplayName = "Given empty branch name When validating Then should have error")]
    public void Given_EmptyBranchName_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.BranchName = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.BranchName);
    }

    [Fact(DisplayName = "Given empty items When validating Then should have error")]
    public void Given_EmptyItems_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.Items = new List<SaleItemRequest>();

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact(DisplayName = "Given item with empty product id When validating Then should have error")]
    public void Given_ItemWithEmptyProductId_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.Items[0].ProductId = Guid.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor("Items[0].ProductId");
    }

    [Fact(DisplayName = "Given item with quantity exceeding max When validating Then should have error")]
    public void Given_ItemWithQuantityExceedingMax_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.Items[0].Quantity = 21;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor("Items[0].Quantity");
    }

    [Fact(DisplayName = "Given item with zero quantity When validating Then should have error")]
    public void Given_ItemWithZeroQuantity_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.Items[0].Quantity = 0;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor("Items[0].Quantity");
    }

    [Fact(DisplayName = "Given item with zero unit price When validating Then should have error")]
    public void Given_ItemWithZeroUnitPrice_When_Validated_Then_ShouldHaveError()
    {
        var request = _fixture.Create<CreateSaleRequest>();
        request.Items[0].UnitPrice = 0;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor("Items[0].UnitPrice");
    }
}
