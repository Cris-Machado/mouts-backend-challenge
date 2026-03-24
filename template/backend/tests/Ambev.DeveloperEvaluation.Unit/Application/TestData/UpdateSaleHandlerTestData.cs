using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

/// <summary>
/// Factory for creating test data for UpdateSale operations.
/// </summary>
public class UpdateSaleHandlerTestData
{
    /// <summary>
    /// Generates a valid UpdateSaleCommand with test data.
    /// </summary>
    public static UpdateSaleCommand GenerateValidCommand(
        Guid? saleId = null,
        string customerName = "Updated Customer",
        string branchName = "Updated Branch")
    {
        return new UpdateSaleCommand(
            saleId ?? Guid.NewGuid(),
            customerName,
            branchName);
    }

    /// <summary>
    /// Generates an UpdateSaleCommand with empty customer name (invalid).
    /// </summary>
    public static UpdateSaleCommand GenerateInvalidCommandEmptyCustomerName()
    {
        return new UpdateSaleCommand(
            Guid.NewGuid(),
            string.Empty,
            "Test Branch");
    }

    /// <summary>
    /// Generates an UpdateSaleCommand with empty branch name (invalid).
    /// </summary>
    public static UpdateSaleCommand GenerateInvalidCommandEmptyBranchName()
    {
        return new UpdateSaleCommand(
            Guid.NewGuid(),
            "Test Customer",
            string.Empty);
    }

    /// <summary>
    /// Generates an UpdateSaleCommand with empty ID (invalid).
    /// </summary>
    public static UpdateSaleCommand GenerateInvalidCommandEmptyId()
    {
        return new UpdateSaleCommand(
            Guid.Empty,
            "Test Customer",
            "Test Branch");
    }
}
