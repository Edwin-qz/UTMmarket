namespace UTM_Market.Core.Entities;

/// <summary>
/// Entidad pura de dominio que representa un producto en el catálogo.
/// </summary>
/// <param name="productId">Identificador único del producto.</param>
/// <param name="name">Nombre descriptivo.</param>
/// <param name="sku">Código de unidad de mantenimiento de stock (EAN-13).</param>
public sealed class Product(int productId, string name, string sku)
{
    public int ProductID { get; init; } = productId;
    public string Name { get; set; } = name;
    public string SKU { get; init; } = sku;
    public string? Brand { get; set; }

    // C# 14: Uso de 'field' para validaciones en el setter sin declarar campo privado manual
    public decimal Price
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentException("El precio no puede ser negativo.") 
            : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentException("El stock no puede ser negativo.") 
            : value;
    }
}
