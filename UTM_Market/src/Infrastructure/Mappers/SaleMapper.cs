using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Orquestador de mapeo para el agregado de Ventas.
/// Gestiona la transformación profunda entre modelos de persistencia y dominio.
/// </summary>
public static class SaleMapper
{
    /// <summary>
    /// Convierte una VentaEntity y sus detalles en un objeto de dominio 'Sale'.
    /// </summary>
    /// <param name="entity">Cabecera de la venta desde la DB.</param>
    /// <param name="details">Colección de detalles relacionados.</param>
    /// <param name="products">Diccionario de productos pre-cargados para evitar múltiples búsquedas.</param>
    public static Sale ToDomain(
        this VentaEntity entity, 
        IEnumerable<DetalleVentaEntity> details, 
        IDictionary<int, Product> products)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(details);

        // Reconstrucción de la raíz del agregado
        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = (SaleStatus)entity.Estatus
        };

        foreach (var detailEntity in details)
        {
            if (!products.TryGetValue(detailEntity.ProductoID, out var product))
                continue;

            // Reconstruimos el detalle preservando el precio histórico de la base de datos
            // C# Init-only properties permiten sobrescribir el valor del constructor en el mapeo
            var detail = new SaleDetail(product, detailEntity.Cantidad)
            {
                DetalleID = detailEntity.DetalleID,
                VentaID = detailEntity.VentaID,
                UnitPrice = detailEntity.PrecioUnitario
            };

            sale.Details.Add(detail);
        }

        return sale;
    }

    /// <summary>
    /// Convierte un objeto de dominio 'Sale' en su representación de persistencia.
    /// Retorna una tupla con la cabecera y la lista de detalles.
    /// </summary>
    public static (VentaEntity Header, IEnumerable<DetalleVentaEntity> Details) ToEntity(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        var header = new VentaEntity(domain.SaleID, domain.Folio)
        {
            FechaVenta = domain.SaleDate,
            TotalArticulos = domain.TotalItems,
            TotalVenta = domain.TotalSale,
            Estatus = (byte)domain.Status
        };

        var details = domain.Details.Select(d => new DetalleVentaEntity(d.DetalleID, domain.SaleID, d.ProductoID)
        {
            PrecioUnitario = d.UnitPrice,
            Cantidad = d.Quantity,
            TotalDetalle = d.TotalDetail
        }).ToList();

        return (header, details);
    }
}
