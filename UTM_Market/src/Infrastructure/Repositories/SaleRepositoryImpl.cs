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
/// Implementación avanzada del repositorio de ventas optimizada para Native AOT.
/// Utiliza ADO.NET puro para evitar la reflexión y optimizar el consumo de memoria.
/// </summary>
public sealed class SaleRepositoryImpl(
    IDbConnectionFactory connectionFactory,
    IProductRepository productRepository) : ISaleRepository
{
    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta ORDER BY FechaVenta DESC";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            var ventaEntity = MapVentaFromReader(reader);
            // Para GetAll asíncrono, hidratamos cada venta individualmente
            // En sistemas de alto volumen, se recomendaría un enfoque de carga por lotes (Batching)
            yield return await HydrateSaleAsync(ventaEntity, cancellationToken);
        }
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE VentaID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            var ventaEntity = MapVentaFromReader(reader);
            return await HydrateSaleAsync(ventaEntity, cancellationToken);
        }

        return null;
    }

    public async Task<Sale?> GetByFolioAsync(string folio, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE Folio = @folio";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@folio", folio);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            var ventaEntity = MapVentaFromReader(reader);
            return await HydrateSaleAsync(ventaEntity, cancellationToken);
        }

        return null;
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var (sql, @params) = BuildFilterQuery(filter);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(@params.ToArray());

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var ventaEntity = MapVentaFromReader(reader);
            yield return await HydrateSaleAsync(ventaEntity, cancellationToken);
        }
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            var (header, details) = sale.ToEntity();

            // 1. Insertar Cabecera
            const string sqlVenta = @"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@folio, @fecha, @articulos, @total, @estatus);
                SELECT SCOPE_IDENTITY();";

            using var cmdVenta = new SqlCommand(sqlVenta, connection, transaction);
            cmdVenta.Parameters.AddWithValue("@folio", header.Folio);
            cmdVenta.Parameters.AddWithValue("@fecha", header.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@articulos", header.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@total", header.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", header.Estatus);

            var ventaId = Convert.ToInt32(await cmdVenta.ExecuteScalarAsync(cancellationToken));

            // 2. Insertar Detalles y Actualizar Stock
            const string sqlDetalle = @"
                INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@ventaId, @productoId, @precio, @cantidad, @totalDetalle);
                
                UPDATE Producto SET Stock = Stock - @cantidad WHERE ProductoID = @productoId;";

            foreach (var d in details)
            {
                using var cmdDetalle = new SqlCommand(sqlDetalle, connection, transaction);
                cmdDetalle.Parameters.AddWithValue("@ventaId", ventaId);
                cmdDetalle.Parameters.AddWithValue("@productoId", d.ProductoID);
                cmdDetalle.Parameters.AddWithValue("@precio", d.PrecioUnitario);
                cmdDetalle.Parameters.AddWithValue("@cantidad", d.Cantidad);
                cmdDetalle.Parameters.AddWithValue("@totalDetalle", d.TotalDetalle);
                await cmdDetalle.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            
            // Retornamos el objeto hidratado con su nuevo ID
            return (await GetByIdAsync(ventaId, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            // Obtener el estado actual antes de actualizar
            const string sqlCheck = "SELECT Estatus FROM Venta WHERE VentaID = @id";
            using var cmdCheck = new SqlCommand(sqlCheck, connection, transaction);
            cmdCheck.Parameters.AddWithValue("@id", sale.SaleID);
            var currentStatus = (byte)await cmdCheck.ExecuteScalarAsync(cancellationToken);

            // 1. Actualizar estado de la venta
            const string sqlUpdate = "UPDATE Venta SET Estatus = @estatus WHERE VentaID = @id";
            using var command = new SqlCommand(sqlUpdate, connection, transaction);
            command.Parameters.AddWithValue("@id", sale.SaleID);
            command.Parameters.AddWithValue("@estatus", (byte)sale.Status);
            var rows = await command.ExecuteNonQueryAsync(cancellationToken);

            // 2. Si se cancela y no estaba cancelada antes, devolver stock
            if (sale.Status == SaleStatus.Cancelled && currentStatus != (byte)SaleStatus.Cancelled)
            {
                var detalles = await GetDetallesInternalAsync(sale.SaleID, connection, transaction, cancellationToken);
                const string sqlRestock = "UPDATE Producto SET Stock = Stock + @cantidad WHERE ProductoID = @productoId";
                
                foreach (var d in detalles)
                {
                    using var cmdRestock = new SqlCommand(sqlRestock, connection, transaction);
                    cmdRestock.Parameters.AddWithValue("@cantidad", d.Cantidad);
                    cmdRestock.Parameters.AddWithValue("@productoId", d.ProductoID);
                    await cmdRestock.ExecuteNonQueryAsync(cancellationToken);
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return rows > 0;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<List<DetalleVentaEntity>> GetDetallesInternalAsync(int ventaId, SqlConnection conn, SqlTransaction trans, CancellationToken ct)
    {
        const string sql = "SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta WHERE VentaID = @ventaId";
        using var command = new SqlCommand(sql, conn, trans);
        command.Parameters.AddWithValue("@ventaId", ventaId);

        var list = new List<DetalleVentaEntity>();
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new DetalleVentaEntity(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2))
            {
                PrecioUnitario = reader.GetDecimal(3),
                Cantidad = reader.GetInt32(4),
                TotalDetalle = reader.GetDecimal(5)
            });
        }
        return list;
    }

    // --- Helpers de Mapeo e Hidratación (AOT Compatible) ---

    private async Task<Sale> HydrateSaleAsync(VentaEntity ventaEntity, CancellationToken ct)
    {
        var detalles = await GetDetallesAsync(ventaEntity.VentaID, ct);
        
        // Obtener productos únicos para el agregado
        var productIds = detalles.Select(d => d.ProductoID).Distinct();
        var productsDict = new Dictionary<int, Product>();
        
        foreach (var pid in productIds)
        {
            var p = await productRepository.GetByIdAsync(pid, ct);
            if (p != null) productsDict[pid] = p;
        }

        return ventaEntity.ToDomain(detalles, productsDict);
    }

    private async Task<List<DetalleVentaEntity>> GetDetallesAsync(int ventaId, CancellationToken ct)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta WHERE VentaID = @ventaId";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ventaId", ventaId);

        var list = new List<DetalleVentaEntity>();
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new DetalleVentaEntity(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2))
            {
                PrecioUnitario = reader.GetDecimal(3),
                Cantidad = reader.GetInt32(4),
                TotalDetalle = reader.GetDecimal(5)
            });
        }
        return list;
    }

    private static VentaEntity MapVentaFromReader(SqlDataReader reader)
    {
        return new VentaEntity(reader.GetInt32(0), reader.GetString(1))
        {
            FechaVenta = reader.GetDateTime(2),
            TotalArticulos = reader.GetInt32(3),
            TotalVenta = reader.GetDecimal(4),
            Estatus = reader.GetByte(5)
        };
    }

    private static (string Sql, List<SqlParameter> Params) BuildFilterQuery(SaleFilter filter)
    {
        var sql = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE 1=1";
        var @params = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            sql += " AND Folio = @folio";
            @params.Add(new SqlParameter("@folio", filter.Folio));
        }

        if (filter.Status.HasValue)
        {
            sql += " AND Estatus = @status";
            @params.Add(new SqlParameter("@status", (byte)filter.Status.Value));
        }

        if (filter.StartDate.HasValue)
        {
            sql += " AND FechaVenta >= @start";
            @params.Add(new SqlParameter("@start", filter.StartDate.Value));
        }

        if (filter.EndDate.HasValue)
        {
            sql += " AND FechaVenta <= @end";
            @params.Add(new SqlParameter("@end", filter.EndDate.Value));
        }

        return (sql, @params);
    }
}
