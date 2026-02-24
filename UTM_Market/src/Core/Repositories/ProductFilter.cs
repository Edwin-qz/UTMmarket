namespace UTM_Market.Core.Repositories;

/// <summary>
/// Criterios de filtrado para consultas de productos.
/// Diseñado para ser compatible con Native AOT al evitar expresiones dinámicas.
/// </summary>
/// <param name="SearchTerm">Término para buscar en Nombre o SKU.</param>
/// <param name="Brand">Filtrar por marca específica.</param>
/// <param name="MinPrice">Precio mínimo (Inclusive).</param>
/// <param name="MaxPrice">Precio máximo (Inclusive).</param>
/// <param name="OnlyInStock">Si es verdadero, solo retorna productos con Stock > 0.</param>
public sealed record ProductFilter(
    string? SearchTerm = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool OnlyInStock = false
);
