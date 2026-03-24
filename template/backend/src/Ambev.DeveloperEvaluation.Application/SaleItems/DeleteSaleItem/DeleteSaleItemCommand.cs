using MediatR;

namespace Ambev.DeveloperEvaluation.Application.SaleItems.DeleteSaleItem;

public record DeleteSaleItemCommand(Guid Id) : IRequest<DeleteSaleItemResult>;
