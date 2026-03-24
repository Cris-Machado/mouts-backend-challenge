using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale;

public class UpdateSaleRequestValidator : AbstractValidator<UpdateSaleRequest>
{
    public UpdateSaleRequestValidator()
    {
        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("CustomerName is required");
        RuleFor(x => x.BranchName).NotEmpty().WithMessage("BranchName is required");
    }
}
