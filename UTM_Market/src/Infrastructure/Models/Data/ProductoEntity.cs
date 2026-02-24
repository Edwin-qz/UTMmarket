namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Modelo de datos para la tabla [Producto].
/// Optimizado para Native AOT y C# 14.
/// </summary>
public partial class ProductoEntity(int productoId, string sku)
{
    public int ProductoID { get; init; } = productoId;
    public string SKU { get; init; } = sku;
    
    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    // C# 14: Validación basada en CK_Producto_Precio
    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    // C# 14: Validación basada en CK_Producto_Stock
    public int Stock
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }
}
