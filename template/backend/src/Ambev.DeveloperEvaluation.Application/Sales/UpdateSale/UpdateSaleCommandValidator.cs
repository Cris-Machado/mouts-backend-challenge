using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleCommandValidator : AbstractValidator<UpdateSaleCommand>
{
    public UpdateSaleCommandValidator()
    {
        RuleFor(x => x.Id).NotEqual(Guid.Empty).WithMessage("Sale ID must be provided");
        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("Customer name must be provided");
        RuleFor(x => x.BranchName).NotEmpty().WithMessage("Branch name must be provided");
    }
}
