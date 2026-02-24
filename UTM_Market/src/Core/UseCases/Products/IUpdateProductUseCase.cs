using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Products;

/// <summary>
/// Caso de Uso para actualizar la información básica de un producto.
/// </summary>
public interface IUpdateProductUseCase
{
    Task<bool> ExecuteAsync(Product product, CancellationToken ct = default);
}
