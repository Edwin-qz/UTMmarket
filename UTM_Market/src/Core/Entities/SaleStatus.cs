namespace UTM_Market.Core.Entities;

/// <summary>
/// Representa los estados posibles de una transacción de venta.
/// </summary>
public enum SaleStatus : byte
{
    Pending = 1,
    Completed = 2,
    Cancelled = 3
}
