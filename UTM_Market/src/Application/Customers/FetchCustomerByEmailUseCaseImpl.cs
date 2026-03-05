using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Customers;

namespace UTM_Market.Application.Customers;

/// <summary>
/// Implementación para buscar un cliente por su correo único.
/// </summary>
public class FetchCustomerByEmailUseCaseImpl(ICustomerRepository repository) : IFetchCustomerByEmailUseCase
{
    public async Task<Customer?> ExecuteAsync(string email, CancellationToken ct = default)
    {
        return await repository.GetByEmailAsync(email, ct);
    }
}
