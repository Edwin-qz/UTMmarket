using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases.Customers;

/// <summary>
/// Contrato para el caso de uso que recupera un cliente por su correo electrónico único.
/// </summary>
public interface IFetchCustomerByEmailUseCase
{
    /// <summary>
    /// Recupera un cliente basado en su correo electrónico único.
    /// </summary>
    /// <param name="email">Correo electrónico exacto.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El cliente encontrado o null si no existe.</returns>
    Task<Customer?> ExecuteAsync(string email, CancellationToken ct = default);
}
