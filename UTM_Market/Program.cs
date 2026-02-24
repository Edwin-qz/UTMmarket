using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using UTM_Market.Infrastructure.DependencyInjection;
using UTM_Market.Application.DependencyInjection;
using UTM_Market.Core.UseCases.Products;
using UTM_Market.Core.Entities;
using System.Globalization;

// 1. Configuración del Host con Soporte para Secretos y Entorno
var builder = Host.CreateApplicationBuilder(args);

// Habilitar User Secrets en Desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// 2. Registro de Capas (DI)
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

using IHost host = builder.Build();

// --- Orquestador Principal de Consola ---

Console.Clear();
Console.WriteLine("""
    ====================================================
               UTM MARKET - RETAIL SYSTEM 2025
    ====================================================
    """);

// Carga automática inicial de datos
using (var initialScope = host.Services.CreateScope())
{
    Console.WriteLine("Connecting to Somee SQL Server... Please wait.");
    await ListAllProducts(initialScope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>());
}

bool exitRequested = false;

while (!exitRequested)
{
    Console.WriteLine("""

    MAIN MENU:
    1. List all products
    2. Search product by ID
    3. Register new product
    4. Exit
    
    Select an option: 
    """);

    var option = Console.ReadLine();

    // Creación de Scope manual para resolver servicios Scoped (Repositories/UseCases)
    using (var scope = host.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        
        try
        {
            switch (option)
            {
                case "1":
                    await ListAllProducts(services.GetRequiredService<IGetAllProductsUseCase>());
                    break;
                case "2":
                    await SearchProductById(services.GetRequiredService<IGetProductByIdUseCase>());
                    break;
                case "3":
                    await RegisterProduct(services.GetRequiredService<ICreateProductUseCase>());
                    break;
                case "4":
                    exitRequested = true;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }
    }
}

Console.WriteLine("Closing system. Goodbye!");

// --- Métodos de Soporte de UX ---

async Task ListAllProducts(IGetAllProductsUseCase useCase)
{
    Console.WriteLine("\n--- Product Catalog ---");
    Console.WriteLine($"{"ID",-5} | {"SKU",-15} | {"Name",-35} | {"Price",-10} | {"Stock",-5}");
    Console.WriteLine(new string('-', 85));

    await foreach (var product in useCase.ExecuteAsync())
    {
        Console.WriteLine($"{product.ProductID,-5} | {product.SKU,-15} | {product.Name,-35} | {product.Price,10:C} | {product.Stock,5}");
    }
}

async Task SearchProductById(IGetProductByIdUseCase useCase)
{
    Console.Write("\nEnter Product ID: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID. Must be an integer.");
        return;
    }

    var product = await useCase.ExecuteAsync(id);
    if (product == null)
    {
        Console.WriteLine("Product not found.");
        return;
    }

    Console.WriteLine($"\nFound: {product.Name} ({product.Brand}) - Price: {product.Price:C} - Stock: {product.Stock}");
}

async Task RegisterProduct(ICreateProductUseCase useCase)
{
    Console.WriteLine("\n--- New Product Registration ---");
    
    Console.Write("Name: ");
    string name = Console.ReadLine() ?? "";
    
    Console.Write("SKU (EAN-13): ");
    string sku = Console.ReadLine() ?? "";
    
    Console.Write("Brand: ");
    string brand = Console.ReadLine() ?? "";

    decimal price = ReadDecimal("Price: ");
    int stock = ReadInt("Initial Stock: ");

    var newProduct = new Product(0, name, sku)
    {
        Brand = brand,
        Price = price,
        Stock = stock
    };

    int newId = await useCase.ExecuteAsync(newProduct);
    Console.WriteLine($"\nProduct registered successfully with ID: {newId}");
}

decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val) && val >= 0)
            return val;
        Console.WriteLine("Invalid amount. Enter a non-negative decimal.");
    }
}

int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int val) && val >= 0)
            return val;
        Console.WriteLine("Invalid number. Enter a non-negative integer.");
    }
}
