using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Provee métodos de extensión estáticos para el mapeo eficiente entre entidades de dominio y persistencia de clientes.
/// Optimizado para .NET 10 Native AOT, evitando el uso de reflexión.
/// </summary>
public static class CustomerMapper
{
    /// <summary>
    /// Transforma una entidad de base de datos <see cref="CustomerEntity"/> al objeto de dominio <see cref="Customer"/>.
    /// </summary>
    /// <param name="entity">La entidad de persistencia de origen.</param>
    /// <returns>Una instancia de la entidad de dominio, o null si la entrada es nula.</returns>
    public static Customer? ToDomain(this CustomerEntity? entity)
    {
        if (entity is null) return null;

        return new Customer(
            entity.CustomerId,
            entity.FullName,
            entity.Email
        )
        {
            IsActive = entity.IsActive
        };
    }

    /// <summary>
    /// Transforma un objeto de dominio <see cref="Customer"/> a su representación de persistencia <see cref="CustomerEntity"/>.
    /// </summary>
    /// <param name="domain">El objeto de dominio de origen.</param>
    /// <returns>Una instancia de la entidad de persistencia, o null si la entrada es nula.</returns>
    public static CustomerEntity? ToEntity(this Customer? domain)
    {
        if (domain is null) return null;

        return new CustomerEntity(
            domain.CustomerId,
            domain.Email
        )
        {
            FullName = domain.FullName,
            IsActive = domain.IsActive
        };
    }
}
