using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Customers;

namespace UTM_Market.Application.Customers;

/// <summary>
/// Implementación para buscar un cliente por su ID único.
/// </summary>
public class FetchCustomerByIdUseCaseImpl(ICustomerRepository repository) : IFetchCustomerByIdUseCase
{
    public async Task<Customer?> ExecuteAsync(int id, CancellationToken ct = default)
    {
        return await repository.GetByIdAsync(id, ct);
    }
}
