namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Modelo de datos para la tabla [Venta].
/// Optimizado para Native AOT y C# 14.
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    public int VentaID { get; init; } = ventaId;
    public string Folio { get; init; } = folio;

    public DateTime FechaVenta { get; set; } = DateTime.Now;
    
    public int TotalArticulos
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    public decimal TotalVenta
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    /// <summary>
    /// Mapeo del campo TINYINT Estatus (1: Pendiente, 2: Completada, 3: Cancelada)
    /// </summary>
    public byte Estatus { get; set; } = 1;
}
