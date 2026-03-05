using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Customers;

namespace UTM_Market.Application.Customers;

/// <summary>
/// Implementación para actualizar la información de un cliente con validaciones de negocio.
/// </summary>
public class UpdateCustomerUseCaseImpl(ICustomerRepository repository) : IUpdateCustomerUseCase
{
    public async Task<bool> ExecuteAsync(Customer customer, CancellationToken ct = default)
    {
        // Validar si el correo ya existe en OTRO cliente
        var existing = await repository.GetByEmailAsync(customer.Email, ct);
        if (existing is not null && existing.CustomerId != customer.CustomerId)
        {
            throw new InvalidOperationException($"Ya existe otro cliente registrado con el correo: {customer.Email}");
        }

        return await repository.UpdateAsync(customer, ct);
    }
}
