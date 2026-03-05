namespace UTM_Market.Core.Entities;

/// <summary>
/// Representa un cliente dentro del dominio de UTM_Market.
/// Esta clase es un POCO puro, diseñado para máxima eficiencia y compatibilidad con Native AOT.
/// </summary>
public class Customer
{
    /// <summary>
    /// Identificador único del cliente.
    /// </summary>
    public int CustomerId { get; init; }

    /// <summary>
    /// Nombre completo del cliente.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico. 
    /// Aplica validación de negocio mediante la palabra clave 'field' de C# 14.
    /// </summary>
    public string Email 
    { 
        get => field;
        set 
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            {
                throw new ArgumentException("El formato del correo electrónico no es válido.", nameof(Email));
            }
            field = value;
        }
    } = string.Empty;

    /// <summary>
    /// Indica si el cliente se encuentra activo en el sistema.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Constructor primario implícito para compatibilidad con serializadores y Native AOT.
    /// </summary>
    public Customer() { }

    /// <summary>
    /// Constructor para inicialización de datos requeridos.
    /// </summary>
    public Customer(int customerId, string fullName, string email)
    {
        CustomerId = customerId;
        FullName = fullName;
        Email = email;
    }
}
