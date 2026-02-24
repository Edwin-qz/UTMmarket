namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Modelo de datos para la tabla [DetalleVenta].
/// Optimizado para Native AOT y C# 14.
/// </summary>
public partial class DetalleVentaEntity(int detalleId, int ventaId, int productoId)
{
    public int DetalleID { get; init; } = detalleId;
    public int VentaID { get; init; } = ventaId;
    public int ProductoID { get; init; } = productoId;

    public decimal PrecioUnitario
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    public int Cantidad
    {
        get => field;
        set => field = value <= 0 ? 1 : value;
    }

    public decimal TotalDetalle
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }
}
