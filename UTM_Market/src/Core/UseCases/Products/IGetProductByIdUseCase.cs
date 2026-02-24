using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Products;

/// <summary>
/// Caso de Uso para obtener un único producto por su identificador.
/// </summary>
public interface IGetProductByIdUseCase
{
    Task<Product?> ExecuteAsync(int productId, CancellationToken ct = default);
}
