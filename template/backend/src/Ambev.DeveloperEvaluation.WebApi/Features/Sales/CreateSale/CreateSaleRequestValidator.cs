using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;

public class CreateSaleRequestValidator : AbstractValidator<CreateSaleRequest>
{
    public CreateSaleRequestValidator()
    {
        RuleFor(x => x.CustomerId).NotEqual(Guid.Empty).WithMessage("Customer ID must be provided");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(255).WithMessage("Customer name is required");
        RuleFor(x => x.BranchId).NotEqual(Guid.Empty).WithMessage("Branch ID must be provided");
        RuleFor(x => x.BranchName).NotEmpty().MaximumLength(255).WithMessage("Branch name is required");
        RuleFor(x => x.Items).NotEmpty().WithMessage("At least one item is required");
        RuleForEach(x => x.Items).SetValidator(new SaleItemRequestValidator());
    }
}

public class SaleItemRequestValidator : AbstractValidator<SaleItemRequest>
{
    public SaleItemRequestValidator()
    {
        RuleFor(x => x.ProductId).NotEqual(Guid.Empty).WithMessage("Product ID must be provided");
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(255).WithMessage("Product name is required");
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(20).WithMessage("Quantity must be between 1 and 20");
        RuleFor(x => x.UnitPrice).GreaterThan(0).WithMessage("Unit price must be greater than 0");
    }
}
