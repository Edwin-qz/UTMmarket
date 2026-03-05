using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;

namespace UTM_Market.Core.UseCases.Customers;

/// <summary>
/// Contrato para el caso de uso que busca clientes basándose en filtros dinámicos.
/// </summary>
public interface ISearchCustomersUseCase
{
    /// <summary>
    /// Busca clientes que cumplan con los criterios especificados.
    /// </summary>
    /// <param name="filter">Objeto con criterios de filtrado.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de objetos de dominio <see cref="Customer"/>.</returns>
    IAsyncEnumerable<Customer> ExecuteAsync(CustomerFilter filter, CancellationToken ct = default);
}
