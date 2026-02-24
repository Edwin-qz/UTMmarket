using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;

namespace UTM_Market.Core.UseCases.Products;

/// <summary>
/// Caso de Uso para realizar búsquedas avanzadas y filtrado de productos.
/// </summary>
public interface ISearchProductsUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default);
}
