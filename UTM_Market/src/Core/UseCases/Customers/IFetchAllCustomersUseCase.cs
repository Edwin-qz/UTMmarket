using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Customers;

/// <summary>
/// Contrato para el caso de uso que recupera todos los clientes mediante streaming asíncrono.
/// </summary>
public interface IFetchAllCustomersUseCase
{
    /// <summary>
    /// Ejecuta la recuperación de todos los clientes registrados.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de objetos de dominio <see cref="Customer"/>.</returns>
    IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken ct = default);
}
