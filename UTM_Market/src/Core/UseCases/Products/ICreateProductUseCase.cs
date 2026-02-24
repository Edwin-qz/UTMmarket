using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Products;

/// <summary>
/// Caso de Uso para registrar un nuevo producto en el catálogo.
/// </summary>
public interface ICreateProductUseCase
{
    Task<int> ExecuteAsync(Product product, CancellationToken ct = default);
}
