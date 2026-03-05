using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Customers;

namespace UTM_Market.Application.Customers;

/// <summary>
/// Implementación para buscar clientes con filtros dinámicos.
/// </summary>
public class SearchCustomersUseCaseImpl(ICustomerRepository repository) : ISearchCustomersUseCase
{
    public IAsyncEnumerable<Customer> ExecuteAsync(CustomerFilter filter, CancellationToken ct = default)
    {
        return repository.FindAsync(filter, ct);
    }
}
