using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Contrato de persistencia para el agregado de Ventas (Sale).
/// Provee abstracciones para la gestión transaccional de ventas y sus detalles.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Recupera todas las ventas mediante un flujo asíncrono (Streaming).
    /// El llamador es responsable de decidir si carga los detalles de forma diferida.
    /// </summary>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una venta completa, incluyendo sus detalles, mediante su identificador único.
    /// </summary>
    /// <returns>La venta con sus detalles hidratados o null si no existe.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una venta por su número de folio único.
    /// </summary>
    Task<Sale?> GetByFolioAsync(string folio, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca ventas que coincidan con los criterios del filtro proporcionado.
    /// </summary>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra una nueva venta en el sistema, incluyendo todas sus partidas (SaleDetails).
    /// Esta operación debe ser tratada como una unidad de trabajo transaccional.
    /// </summary>
    /// <param name="sale">Objeto de dominio Sale listo para persistir.</param>
    /// <returns>La instancia de la venta con su identidad (SaleID) generada.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza el estado o la información de una venta existente.
    /// </summary>
    /// <returns>Verdadero si la actualización fue exitosa.</returns>
    Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
}
