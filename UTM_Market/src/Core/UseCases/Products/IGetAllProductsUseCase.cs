using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Products;

/// <summary>
/// Caso de Uso para recuperar el catálogo completo de productos mediante streaming.
/// </summary>
public interface IGetAllProductsUseCase
{
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default);
}
