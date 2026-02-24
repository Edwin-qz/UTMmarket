using System.Data;

namespace UTM_Market.Infrastructure.Persistence;

/// <summary>
/// Contrato para la creación de conexiones a la base de datos.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea e inicializa una nueva conexión a SQL Server.
    /// </summary>
    IDbConnection CreateConnection();
}
