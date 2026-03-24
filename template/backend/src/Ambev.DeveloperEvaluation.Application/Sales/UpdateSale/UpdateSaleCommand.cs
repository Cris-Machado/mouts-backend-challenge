using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleCommand : IRequest<UpdateSaleResult>
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;

    public UpdateSaleCommand() { }

    public UpdateSaleCommand(Guid id, string customerName, string branchName)
    {
        Id = id;
        CustomerName = customerName;
        BranchName = branchName;
    }
}
