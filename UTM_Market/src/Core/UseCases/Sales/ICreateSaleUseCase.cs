using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Sales;

/// <summary>
/// Case for orchestrating the creation of a new sale aggregate.
/// Handles domain validation and persistence.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the creation of a sale.
    /// </summary>
    /// <param name="sale">Domain aggregate to persist.</param>
    /// <returns>The persisted sale with generated ID and folio.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default);
}
