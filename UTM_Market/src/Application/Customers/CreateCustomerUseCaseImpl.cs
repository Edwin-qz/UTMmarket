using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Customers;

namespace UTM_Market.Application.Customers;

/// <summary>
/// Implementación para crear un nuevo cliente con validaciones de negocio.
/// </summary>
public class CreateCustomerUseCaseImpl(ICustomerRepository repository) : ICreateCustomerUseCase
{
    public async Task<Customer> ExecuteAsync(Customer customer, CancellationToken ct = default)
    {
        // Validar si el correo ya existe
        var existing = await repository.GetByEmailAsync(customer.Email, ct);
        if (existing is not null)
        {
            throw new InvalidOperationException($"Ya existe un cliente registrado con el correo: {customer.Email}");
        }

        return await repository.AddAsync(customer, ct);
    }
}
