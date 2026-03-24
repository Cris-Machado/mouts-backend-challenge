using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.SaleItems.GetSaleItem;

public class GetSaleItemValidator : AbstractValidator<GetSaleItemCommand>
{
    public GetSaleItemValidator()
    {
        RuleFor(x => x.Id).NotEqual(Guid.Empty);
    }
}
