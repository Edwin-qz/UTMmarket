using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Customers;

/// <summary>
/// Contrato para el caso de uso que actualiza la información de un cliente existente.
/// </summary>
public interface IUpdateCustomerUseCase
{
    /// <summary>
    /// Actualiza la información completa de un cliente.
    /// </summary>
    /// <param name="customer">Objeto de dominio con la información actualizada.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>True si la actualización fue exitosa; de lo contrario, false.</returns>
    Task<bool> ExecuteAsync(Customer customer, CancellationToken ct = default);
}
