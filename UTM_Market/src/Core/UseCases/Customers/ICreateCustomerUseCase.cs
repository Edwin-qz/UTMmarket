using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Customers;

/// <summary>
/// Contrato para el caso de uso que registra un nuevo cliente en el sistema.
/// </summary>
public interface ICreateCustomerUseCase
{
    /// <summary>
    /// Crea un nuevo cliente.
    /// </summary>
    /// <param name="customer">Objeto de dominio con los datos del nuevo cliente.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El cliente creado con su identificador único asignado.</returns>
    Task<Customer> ExecuteAsync(Customer customer, CancellationToken ct = default);
}
