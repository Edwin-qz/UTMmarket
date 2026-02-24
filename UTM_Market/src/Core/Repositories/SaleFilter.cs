using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Criterios de filtrado para la búsqueda de transacciones de venta.
/// </summary>
/// <param name="StartDate">Fecha de inicio del rango de búsqueda.</param>
/// <param name="EndDate">Fecha de fin del rango de búsqueda.</param>
public sealed record SaleFilter(DateTime? StartDate = null, DateTime? EndDate = null)
{
    public string? Folio { get; init; }
    public SaleStatus? Status { get; init; }

    // C# 14: Validación de rango de precios usando 'field'
    public decimal? MinTotal
    {
        get => field;
        init => field = value < 0 ? 0 : value;
    }

    public decimal? MaxTotal
    {
        get => field;
        init => field = value < 0 ? 0 : value;
    }
}
