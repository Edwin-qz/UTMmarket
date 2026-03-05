namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Entidad de infraestructura que representa la tabla 'Customer' en SQL Server.
/// Diseñada para alto rendimiento y compatibilidad con Native AOT.
/// </summary>
public partial class CustomerEntity(int CustomerId, string Email)
{
    /// <summary>
    /// Mapeo de columna [CustomerId] (INT).
    /// </summary>
    public int CustomerId { get; init; } = CustomerId;

    /// <summary>
    /// Mapeo de columna [FullName] (NVARCHAR(150)).
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Mapeo de columna [Email] (NVARCHAR(150)).
    /// Replica la restricción CK_Customer_Email de la base de datos.
    /// </summary>
    public string Email 
    { 
        get => field;
        set 
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@')) 
                throw new ArgumentException("Email must contain @ character to match DB constraint.");
            field = value;
        }
    } = Email;

    /// <summary>
    /// Mapeo de columna [IsActive] (BIT).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Constructor vacío requerido para compatibilidad con serializadores y mapeo manual sin Primary Constructor.
    /// </summary>
    public CustomerEntity() : this(0, string.Empty) { }
}
