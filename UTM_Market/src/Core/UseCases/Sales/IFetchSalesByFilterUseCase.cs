using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;

namespace UTM_Market.Core.UseCases.Sales;

/// <summary>
/// Case for retrieving sales based on business filtering criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default);
}
