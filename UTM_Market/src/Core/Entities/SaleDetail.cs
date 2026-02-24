namespace UTM_Market.Core.Entities;

/// <summary>
/// Representa el detalle individual de una partida dentro de una venta.
/// </summary>
public sealed class SaleDetail
{
    // Primary constructor no utilizado aquí para demostrar flexibilidad en la captura de precios
    public int DetalleID { get; init; }
    public int VentaID { get; init; }
    public int ProductoID { get; init; }
    
    // El producto es necesario para la inicialización
    public Product Product { get; init; }

    public decimal UnitPrice { get; init; }
    public int Quantity { get; set; }

    // Propiedad calculada pura
    public decimal TotalDetail => UnitPrice * Quantity;

    /// <summary>
    /// Crea un detalle capturando el precio actual del producto para el registro histórico.
    /// </summary>
    public SaleDetail(Product product, int quantity)
    {
        Product = product ?? throw new ArgumentNullException(nameof(product));
        ProductoID = product.ProductID;
        UnitPrice = product.Price;
        Quantity = quantity > 0 ? quantity : throw new ArgumentException("La cantidad debe ser mayor a cero.");
    }
}
