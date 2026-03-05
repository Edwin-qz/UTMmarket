using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Customers;

namespace UTM_Market.Application.Customers;

/// <summary>
/// Implementación para actualizar el estado de un cliente de forma atómica.
/// </summary>
public class UpdateCustomerStatusUseCaseImpl(ICustomerRepository repository) : IUpdateCustomerStatusUseCase
{
    public async Task<bool> ExecuteAsync(int id, bool isActive, CancellationToken ct = default)
    {
        return await repository.UpdateStatusAsync(id, isActive, ct);
    }
}
