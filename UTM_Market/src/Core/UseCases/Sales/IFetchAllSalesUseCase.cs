using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Sales;

/// <summary>
/// Case for streaming all sales from the system.
/// Optimized for .NET 10 high-performance data flow.
/// </summary>
public interface IFetchAllSalesUseCase
{
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default);
}
