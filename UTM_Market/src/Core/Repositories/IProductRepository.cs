using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Contrato de persistencia para la entidad Product.
/// Define operaciones asíncronas optimizadas para .NET 10 y Native AOT.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos mediante streaming asíncrono.
    /// </summary>
    /// <returns>Una secuencia asíncrona de objetos Product.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene un producto por su identificador único de base de datos.
    /// </summary>
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Obtiene un producto por su código único SKU.
    /// </summary>
    Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default);

    /// <summary>
    /// Busca productos basados en criterios específicos utilizando streaming.
    /// </summary>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Registra un nuevo producto en el sistema.
    /// </summary>
    /// <returns>El identificador generado para el nuevo producto.</returns>
    Task<int> AddAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Actualiza la información general de un producto existente.
    /// </summary>
    /// <returns>Verdadero si la operación fue exitosa.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Realiza una actualización atómica del inventario de un producto.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="newStock">Nueva cantidad en inventario.</param>
    /// <returns>Verdadero si el stock fue actualizado.</returns>
    Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken ct = default);
}
