using Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.WebApi.Features.Sales;

/// <summary>
/// Tests for UpdateSaleRequestValidator to ensure request validation rules are correctly applied.
/// </summary>
public class UpdateSaleRequestValidatorTests
{
    private readonly UpdateSaleRequestValidator _validator = new();

    [Fact]
    public void ShouldAcceptValidRequest()
    {
        var request = BuildValidRequest();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectMissingCustomerName(string customerName)
    {
        var request = BuildValidRequest();
        request.CustomerName = customerName;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.CustomerName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectMissingBranchName(string branchName)
    {
        var request = BuildValidRequest();
        request.BranchName = branchName;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.BranchName);
    }

    private static UpdateSaleRequest BuildValidRequest() => new()
    {
        CustomerName = "Customer Name",
        BranchName = "Branch Name"
    };
}
