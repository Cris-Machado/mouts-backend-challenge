using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.SaleItems.UpdateSaleItem;

public class UpdateSaleItemHandler : IRequestHandler<UpdateSaleItemCommand, UpdateSaleItemResult>
{
    private readonly ISaleItemRepository _repository;
    private readonly IMapper _mapper;

    public UpdateSaleItemHandler(ISaleItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<UpdateSaleItemResult> Handle(UpdateSaleItemCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateSaleItemValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"Sale item with ID {request.Id} not found");

        // TODO: move this mutation to a SaleItem.Update() method in the domain
        entity.ProductId = request.ProductId;
        entity.ProductName = request.ProductName;
        entity.Quantity = request.Quantity;
        entity.UnitPrice = request.UnitPrice;
        entity.Discount = request.Discount;
        entity.TotalAmount = (request.Quantity * request.UnitPrice) - request.Discount;
        entity.Status = request.Status;

        await _repository.UpdateAsync(entity, cancellationToken);

        return _mapper.Map<UpdateSaleItemResult>(entity);
    }
}
