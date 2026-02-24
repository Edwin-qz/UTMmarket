namespace UTM_Market.Core.UseCases.Products;

/// <summary>
/// Caso de Uso atómico para la gestión del inventario físico de un producto.
/// </summary>
public interface IUpdateProductStockUseCase
{
    Task<bool> ExecuteAsync(int productId, int newStock, CancellationToken ct = default);
}
