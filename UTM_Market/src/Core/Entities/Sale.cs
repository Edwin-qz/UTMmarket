using System.Collections.ObjectModel;

namespace UTM_Market.Core.Entities;

/// <summary>
/// Entidad Raíz de Agregado que representa una transacción de venta completa.
/// </summary>
public sealed class Sale(int saleId, string folio)
{
    public int SaleID { get; init; } = saleId;
    public string Folio { get; init; } = folio;
    
    // C# 14: Inicialización con valor por defecto simplificada
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    // Colección de detalles
    public List<SaleDetail> Details { get; } = [];

    // Agregación dinámica (Lógica de negocio pura)
    public int TotalItems => Details.Sum(d => d.Quantity);
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);

    public void AddDetail(Product product, int quantity)
    {
        Details.Add(new SaleDetail(product, quantity));
    }
}
