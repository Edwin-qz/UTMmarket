using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Clase estática que provee métodos de extensión para el mapeo bidireccional
/// entre las entidades de dominio y los modelos de persistencia de Producto.
/// Optimizado para .NET 10 Native AOT.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Convierte un modelo de base de datos 'ProductoEntity' en una entidad pura de dominio 'Product'.
    /// </summary>
    /// <param name="entity">Instancia de persistencia obtenida de SQL Server.</param>
    /// <returns>Objeto de negocio de tipo 'Product'.</returns>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // Uso de Primary Constructor de Product (C# 14 Syntax)
        var domain = new Product(entity.ProductoID, entity.Nombre, entity.SKU)
        {
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };

        return domain;
    }

    /// <summary>
    /// Convierte una entidad de negocio 'Product' en un modelo de base de datos 'ProductoEntity'.
    /// </summary>
    /// <param name="domain">Instancia del dominio pura.</param>
    /// <returns>Modelo de persistencia listo para Dapper o ADO.NET.</returns>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        // Uso de Primary Constructor de ProductoEntity (C# 14 Syntax)
        var entity = new ProductoEntity(domain.ProductID, domain.SKU)
        {
            Nombre = domain.Name,
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };

        return entity;
    }
}
