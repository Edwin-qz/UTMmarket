using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Customers;

namespace UTM_Market.Application.Customers;

/// <summary>
/// Implementación para recuperar todos los clientes mediante streaming.
/// </summary>
public class FetchAllCustomersUseCaseImpl(ICustomerRepository repository) : IFetchAllCustomersUseCase
{
    public IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken ct = default)
    {
        return repository.GetAllAsync(ct);
    }
}
