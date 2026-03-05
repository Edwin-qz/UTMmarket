using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Customers;

/// <summary>
/// Contrato para el caso de uso que recupera un cliente por su identificador único.
/// </summary>
public interface IFetchCustomerByIdUseCase
{
    /// <summary>
    /// Recupera un cliente basado en su ID único.
    /// </summary>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El cliente encontrado o null si no existe.</returns>
    Task<Customer?> ExecuteAsync(int id, CancellationToken ct = default);
}
