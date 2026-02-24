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
/// Implementación de alto rendimiento para el repositorio de productos.
/// Diseñada específicamente para Native AOT eliminando el uso de reflexión.
/// </summary>
public sealed class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE SKU = @sku";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@sku", sku);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var (sql, parameters) = BuildFilterQuery(filter);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters.ToArray());

        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<int> AddAsync(Product product, CancellationToken ct = default)
    {
        var entity = product.ToEntity();
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock)
            VALUES (@nombre, @sku, @marca, @precio, @stock);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(ct);
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken ct = default)
    {
        var entity = product.ToEntity();
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            UPDATE Producto 
            SET Nombre = @nombre, Marca = @marca, Precio = @precio, Stock = @stock
            WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var rows = await command.ExecuteNonQueryAsync(ct);
        return rows > 0;
    }

    public async Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "UPDATE Producto SET Stock = @stock WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@stock", newStock);

        var rows = await command.ExecuteNonQueryAsync(ct);
        return rows > 0;
    }

    // --- Mapeo Manual (AOT Helper) ---
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        return new ProductoEntity(
            reader.GetInt32(reader.GetOrdinal("ProductoID")),
            reader.GetString(reader.GetOrdinal("SKU"))
        )
        {
            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
            Marca = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString(reader.GetOrdinal("Marca")),
            Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
            Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
        };
    }

    private static (string Sql, List<SqlParameter> Parameters) BuildFilterQuery(ProductFilter filter)
    {
        var sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE 1=1";
        var @params = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            sql += " AND (Nombre LIKE @search OR SKU LIKE @search)";
            @params.Add(new SqlParameter("@search", $"%{filter.SearchTerm}%"));
        }

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            sql += " AND Marca = @brand";
            @params.Add(new SqlParameter("@brand", filter.Brand));
        }

        if (filter.MinPrice.HasValue)
        {
            sql += " AND Precio >= @min";
            @params.Add(new SqlParameter("@min", filter.MinPrice.Value));
        }

        if (filter.OnlyInStock)
        {
            sql += " AND Stock > 0";
        }

        return (sql, @params);
    }
}
