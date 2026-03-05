using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Mappers;
using UTM_Market.Infrastructure.Models.Data;
using UTM_Market.Infrastructure.Persistence;

namespace UTM_Market.Infrastructure.Repositories;

/// <summary>
/// Implementación de alto rendimiento para el repositorio de clientes.
/// Diseñada para Native AOT eliminando el uso de reflexión mediante mapeo manual.
/// </summary>
/// <param name="connectionFactory">Fábrica de conexiones a base de datos.</param>
public sealed class CustomerRepositoryImpl(IDbConnectionFactory connectionFactory) : ICustomerRepository
{
    private const string BaseSelectSql = "SELECT CustomerId, FullName, Email, IsActive FROM Customer";

    public async IAsyncEnumerable<Customer> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand(BaseSelectSql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain()!;
        }
    }

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sql = $"{BaseSelectSql} WHERE CustomerId = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sql = $"{BaseSelectSql} WHERE Email = @email";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@email", email);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Customer> FindAsync(CustomerFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var (sql, parameters) = BuildFilterQuery(filter);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters.ToArray());

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain()!;
        }
    }

    public async Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        var entity = customer.ToEntity()!;
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            INSERT INTO Customer (FullName, Email, IsActive)
            VALUES (@fullName, @email, @isActive);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@fullName", entity.FullName);
        command.Parameters.AddWithValue("@email", entity.Email);
        command.Parameters.AddWithValue("@isActive", entity.IsActive);

        var id = (int)(await command.ExecuteScalarAsync(cancellationToken) ?? 0);
        
        // Retornamos el objeto persistido con su ID
        return new Customer(id, customer.FullName, customer.Email)
        {
            IsActive = customer.IsActive
        };
    }

    public async Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        var entity = customer.ToEntity()!;
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            UPDATE Customer 
            SET FullName = @fullName, Email = @email, IsActive = @isActive
            WHERE CustomerId = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", entity.CustomerId);
        command.Parameters.AddWithValue("@fullName", entity.FullName);
        command.Parameters.AddWithValue("@email", entity.Email);
        command.Parameters.AddWithValue("@isActive", entity.IsActive);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "UPDATE Customer SET IsActive = @isActive WHERE CustomerId = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@isActive", isActive);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    // --- Mapeo Manual (Native AOT Support) ---
    private static CustomerEntity MapFromReader(SqlDataReader reader)
    {
        return new CustomerEntity(
            reader.GetInt32(reader.GetOrdinal("CustomerId")),
            reader.GetString(reader.GetOrdinal("Email"))
        )
        {
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
        };
    }

    private static (string Sql, List<SqlParameter> Parameters) BuildFilterQuery(CustomerFilter filter)
    {
        var sql = $"{BaseSelectSql} WHERE 1=1";
        var @params = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            sql += " AND FullName LIKE @fullName";
            @params.Add(new SqlParameter("@fullName", $"%{filter.FullName}%"));
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            sql += " AND Email LIKE @email";
            @params.Add(new SqlParameter("@email", $"%{filter.Email}%"));
        }

        if (filter.IsActive.HasValue)
        {
            sql += " AND IsActive = @isActive";
            @params.Add(new SqlParameter("@isActive", filter.IsActive.Value));
        }

        return (sql, @params);
    }
}
