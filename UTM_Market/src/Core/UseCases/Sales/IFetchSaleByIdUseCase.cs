using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Sales;

/// <summary>
/// Case for retrieving a specific sale with its full aggregate (details).
/// </summary>
public interface IFetchSaleByIdUseCase
{
    Task<Sale?> ExecuteAsync(int saleId, CancellationToken ct = default);
}
