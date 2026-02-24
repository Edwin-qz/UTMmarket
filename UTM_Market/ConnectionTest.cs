using Microsoft.Data.SqlClient;
using System;
using System.Threading.Tasks;

namespace UTM_Market.Diagnostics;

public static class ConnectionTest
{
    public static async Task Run(string connectionString)
    {
        Console.WriteLine("\n--- DIAGNOSTICO DE CONEXION ---");
        try
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("Error: La cadena de conexion esta vacia.");
                return;
            }

            using var conn = new SqlConnection(connectionString);
            Console.WriteLine($"Conectando a: {conn.DataSource}...");
            await conn.OpenAsync();
            Console.WriteLine("Conexion exitosa.");

            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Producto", conn);
            var result = await cmd.ExecuteScalarAsync();
            int count = Convert.ToInt32(result);
            Console.WriteLine($"Tabla 'Producto' encontrada. Registros: {count}");
            
            if (count == 0)
            {
                Console.WriteLine("Atencion: La tabla existe pero no tiene productos.");
            }
            else
            {
                Console.WriteLine("Datos detectados correctamente.");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error SQL: {ex.Message} (Error #{ex.Number})");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error General: {ex.Message}");
        }
        Console.WriteLine("-------------------------------\n");
    }
}
