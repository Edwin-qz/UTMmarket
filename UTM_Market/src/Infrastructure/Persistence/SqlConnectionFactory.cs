using System.Data;
using Microsoft.Data.SqlClient;

namespace UTM_Market.Infrastructure.Persistence;

/// <summary>
/// Factoría de conexiones SQL Server optimizada para .NET 10.
/// </summary>
public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    /// <summary>
    /// Cadena de conexión con validación mediante 'field' de C# 14.
    /// </summary>
    public string ConnectionString 
    { 
        get => field;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La cadena de conexión no puede estar vacía.");
            
            field = value;
        }
    }

    public SqlConnectionFactory(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public IDbConnection CreateConnection() => new SqlConnection(ConnectionString);
}
