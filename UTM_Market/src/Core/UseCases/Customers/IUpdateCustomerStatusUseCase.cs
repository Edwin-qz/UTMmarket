namespace UTM_Market.Core.UseCases.Customers;

/// <summary>
/// Contrato para el caso de uso que actualiza de manera atómica el estado de activación de un cliente.
/// </summary>
public interface IUpdateCustomerStatusUseCase
{
    /// <summary>
    /// Cambia el estado de activación (IsActive) de un cliente.
    /// </summary>
    /// <param name="id">Identificador único del cliente.</param>
    /// <param name="isActive">Nuevo estado de activación.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>True si el estado se actualizó correctamente; de lo contrario, false.</returns>
    Task<bool> ExecuteAsync(int id, bool isActive, CancellationToken ct = default);
}
