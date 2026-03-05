using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using UTM_Market.Infrastructure.DependencyInjection;
using UTM_Market.Application.DependencyInjection;
using UTM_Market.Application.Customers;
using UTM_Market.Application.Sales;
using UTM_Market.Core.UseCases.Products;
using UTM_Market.Core.UseCases.Sales;
using UTM_Market.Core.Repositories;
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

// Diagnostic: Print all configuration keys
Console.WriteLine("--- Configuration Keys ---");
foreach (var config in builder.Configuration.AsEnumerable())
{
    Console.WriteLine($"{config.Key} = {config.Value}");
}
Console.WriteLine("--------------------------");

// 2. Registro de Capas (DI)
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

using IHost host = builder.Build();

// --- Orquestador Principal de Consola ---

Console.Clear();
Console.WriteLine("====================================================");
Console.WriteLine("           UTM MARKET - RETAIL SYSTEM 2025");
Console.WriteLine("====================================================");

bool exitRequested = false;

while (!exitRequested)
{
    Console.WriteLine("\nMAIN MENU:");
    Console.WriteLine("1. Manage Products");
    Console.WriteLine("2. Manage Customers");
    Console.WriteLine("3. Manage Sales");
    Console.WriteLine("4. Exit");
    Console.WriteLine("\nSelect an option: ");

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
                    await ShowProductMenu(services);
                    break;
                case "2":
                    await CustomerConsoleUI.ShowMenuAsync(services);
                    break;
                case "3":
                    await ShowSaleMenu(services);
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

// --- Sub-Menús y Orquestadores ---

async Task ShowProductMenu(IServiceProvider services)
{
    bool back = false;
    while (!back)
    {
        Console.WriteLine("\nPRODUCT MANAGEMENT:");
        Console.WriteLine("1. List all products");
        Console.WriteLine("2. Search product by ID");
        Console.WriteLine("3. Register new product");
        Console.WriteLine("4. Back");
        Console.WriteLine("\nSelect an option: ");

        var opt = Console.ReadLine();
        switch (opt)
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
                back = true;
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
}

async Task ShowSaleMenu(IServiceProvider services)
{
    bool back = false;
    while (!back)
    {
        Console.WriteLine("\nSALES MANAGEMENT:");
        Console.WriteLine("1. List all sales");
        Console.WriteLine("2. Search sale by ID");
        Console.WriteLine("3. Search sales by filter (Dates/Folio/Status)");
        Console.WriteLine("4. Register new sale");
        Console.WriteLine("5. Update sale status");
        Console.WriteLine("6. Back");
        Console.WriteLine("\nSelect an option: ");

        var opt = Console.ReadLine();
        switch (opt)
        {
            case "1":
                await ListAllSales(services.GetRequiredService<IFetchAllSalesUseCase>());
                break;
            case "2":
                await SearchSaleById(services.GetRequiredService<IFetchSaleByIdUseCase>());
                break;
            case "3":
                await SearchSalesByFilter(services.GetRequiredService<IFetchSalesByFilterUseCase>());
                break;
            case "4":
                await RegisterSale(
                    services.GetRequiredService<ICreateSaleUseCase>(),
                    services.GetRequiredService<IGetProductByIdUseCase>());
                break;
            case "5":
                await UpdateSaleStatus(services.GetRequiredService<IUpdateSaleStatusUseCase>());
                break;
            case "6":
                back = true;
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
}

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

async Task ListAllSales(IFetchAllSalesUseCase useCase)
{
    Console.WriteLine("\n--- Sales History ---");
    Console.WriteLine($"{"ID",-5} | {"Folio",-15} | {"Date",-20} | {"Status",-12} | {"Total",-10}");
    Console.WriteLine(new string('-', 75));

    await foreach (var sale in useCase.ExecuteAsync())
    {
        Console.WriteLine($"{sale.SaleID,-5} | {sale.Folio,-15} | {sale.SaleDate,-20:g} | {sale.Status,-12} | {sale.TotalSale,10:C}");
    }
}

async Task SearchSaleById(IFetchSaleByIdUseCase useCase)
{
    int id = ReadInt("\nEnter Sale ID: ");
    var sale = await useCase.ExecuteAsync(id);

    if (sale == null)
    {
        Console.WriteLine("Sale not found.");
        return;
    }

    Console.WriteLine($"\nFolio: {sale.Folio} - Date: {sale.SaleDate} - Status: {sale.Status} - Total: {sale.TotalSale:C}");
    foreach (var detail in sale.Details)
    {
        Console.WriteLine($"  - {detail.Product.Name} x {detail.Quantity} (@{detail.UnitPrice:C}) = {detail.TotalDetail:C}");
    }
}

async Task SearchSalesByFilter(IFetchSalesByFilterUseCase useCase)
{
    Console.WriteLine("\n--- Filtered Sales Search ---");
    
    Console.Write("Start Date (yyyy-mm-dd, blank to skip): ");
    DateTime? startDate = DateTime.TryParse(Console.ReadLine(), out var sd) ? sd : null;
    
    Console.Write("End Date (yyyy-mm-dd, blank to skip): ");
    DateTime? endDate = DateTime.TryParse(Console.ReadLine(), out var ed) ? ed : null;

    Console.Write("Folio contains (blank to skip): ");
    string? folio = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(folio)) folio = null;

    Console.Write("Status (1: Pending, 2: Completed, 3: Cancelled, Enter: All): ");
    string statusInput = Console.ReadLine() ?? "";
    SaleStatus? status = statusInput switch { "1" => SaleStatus.Pending, "2" => SaleStatus.Completed, "3" => SaleStatus.Cancelled, _ => null };

    var filter = new SaleFilter(startDate, endDate) { Folio = folio, Status = status };

    Console.WriteLine($"\n{"ID",-5} | {"Folio",-15} | {"Date",-20} | {"Status",-12} | {"Total",-10}");
    Console.WriteLine(new string('-', 75));

    await foreach (var sale in useCase.ExecuteAsync(filter))
    {
        Console.WriteLine($"{sale.SaleID,-5} | {sale.Folio,-15} | {sale.SaleDate,-20:g} | {sale.Status,-12} | {sale.TotalSale,10:C}");
    }
}

async Task RegisterSale(ICreateSaleUseCase saleUseCase, IGetProductByIdUseCase productUseCase)
{
    Console.WriteLine("\n--- New Sale Registration ---");
    string folio = "SL-" + DateTime.Now.Ticks.ToString().Substring(10);
    var sale = new Sale(0, folio);

    bool adding = true;
    while (adding)
    {
        int productId = ReadInt("Product ID to add: ");
        var product = await productUseCase.ExecuteAsync(productId);

        if (product == null)
        {
            Console.WriteLine("Product not found.");
        }
        else
        {
            int qty = ReadInt($"Quantity (Stock: {product.Stock}): ");
            sale.AddDetail(product, qty);
            Console.WriteLine($"Added: {product.Name} x {qty}");
        }

        Console.Write("Add another item? (y/n): ");
        adding = Console.ReadLine()?.ToLower() == "y";
    }

    if (sale.Details.Count > 0)
    {
        Console.WriteLine($"\nTotal Sale: {sale.TotalSale:C}");
        Console.Write("Confirm sale? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            var result = await saleUseCase.ExecuteAsync(sale);
            Console.WriteLine($"[SUCCESS] Sale registered with ID: {result.SaleID}");
        }
    }
}

async Task UpdateSaleStatus(IUpdateSaleStatusUseCase useCase)
{
    int id = ReadInt("\nEnter Sale ID: ");
    Console.Write("New Status (2: Completed, 3: Cancelled): ");
    string opt = Console.ReadLine() ?? "";
    SaleStatus status = opt == "2" ? SaleStatus.Completed : SaleStatus.Cancelled;

    bool success = await useCase.ExecuteAsync(id, status);
    if (success) Console.WriteLine("[SUCCESS] Sale status updated.");
    else Console.WriteLine("[ERROR] Failed to update status.");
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
