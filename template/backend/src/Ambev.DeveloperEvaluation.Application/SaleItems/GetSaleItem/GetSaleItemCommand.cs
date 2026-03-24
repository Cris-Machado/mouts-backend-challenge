using MediatR;

namespace Ambev.DeveloperEvaluation.Application.SaleItems.GetSaleItem;

public record GetSaleItemCommand(Guid Id) : IRequest<GetSaleItemResult>;
