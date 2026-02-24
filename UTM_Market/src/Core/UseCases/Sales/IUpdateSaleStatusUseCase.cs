using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Sales;

/// <summary>
/// Case for specialized atomic update of a sale's status.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Updates the status of an existing sale.
    /// </summary>
    Task<bool> ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken ct = default);
}
