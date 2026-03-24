using Ambev.DeveloperEvaluation.Application.Sales.CancelSale;
using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class SaleCommandValidatorsTests
{
    [Fact]
    public void UpdateSaleValidator_ShouldRejectEmptyId()
    {
        var validator = new UpdateSaleCommandValidator();
        var command = new UpdateSaleCommand(Guid.Empty, "Customer", "Branch");

        var result = validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void UpdateSaleValidator_ShouldRejectMissingNames()
    {
        var validator = new UpdateSaleCommandValidator();
        var command = new UpdateSaleCommand(Guid.NewGuid(), string.Empty, string.Empty);

        var result = validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.CustomerName);
        result.ShouldHaveValidationErrorFor(x => x.BranchName);
    }

    [Fact]
    public void CancelSaleValidator_ShouldRejectEmptyId()
    {
        var validator = new CancelSaleCommandValidator();
        var command = new CancelSaleCommand(Guid.Empty);

        var result = validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void GetSaleValidator_ShouldRejectEmptyId()
    {
        var validator = new GetSaleCommandValidator();
        var command = new GetSaleCommand(Guid.Empty);

        var result = validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }
}
